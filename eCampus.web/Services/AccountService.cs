using eCampus.web.Common;
using eCampus.web.Data;
using eCampus.web.Models;
using eCampus.web.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace eCampus.web.Services;

public record ServiceResult(bool Succeeded, string? Error = null, string? Warning = null);

public interface IAccountService
{
    Task<List<UserListItemVm>> GetAllUsersAsync();
    Task<AdminDashboardVm> GetAdminDashboardAsync();
    Task<ServiceResult> CreateUserAsync(CreateUserVm vm, string role, string adminUserId);
    Task<ServiceResult> ToggleActivationAsync(string targetUserId, string adminUserId, bool activate);
    string? ValidateInstitutionEmail(string? email);
}

public class AccountService : IAccountService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly ApplicationDbContext _db;
    private readonly INotificationService _notification;
    private readonly ILogger<AccountService> _logger;

    public AccountService(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        ApplicationDbContext db,
        INotificationService notification,
        ILogger<AccountService> logger)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _db = db;
        _notification = notification;
        _logger = logger;
    }

    public string? ValidateInstitutionEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email)) return "L'email est obligatoire.";
        var trimmed = email.Trim();
        var at = trimmed.IndexOf('@');
        if (at <= 0) return "La partie locale avant @ est obligatoire.";
        if (!trimmed.EndsWith(AppConstants.AllowedEmailDomain, StringComparison.OrdinalIgnoreCase))
            return $"L'email doit se terminer par {AppConstants.AllowedEmailDomain}.";
        return null;
    }

    public async Task<List<UserListItemVm>> GetAllUsersAsync()
    {
        var users = await _userManager.Users
            .OrderBy(u => u.Nom).ThenBy(u => u.Prenom)
            .ToListAsync();

        var result = new List<UserListItemVm>(users.Count);
        foreach (var u in users)
        {
            var roles = await _userManager.GetRolesAsync(u);
            result.Add(new UserListItemVm
            {
                Id = u.Id,
                Nom = u.Nom,
                Prenom = u.Prenom,
                Email = u.Email ?? string.Empty,
                Roles = string.Join(", ", roles),
                IsActive = u.IsActive && !IsLockedOut(u),
                MustChangePassword = u.MustChangePassword
            });
        }
        return result;
    }

    public async Task<AdminDashboardVm> GetAdminDashboardAsync()
    {
        var users = await GetAllUsersAsync();
        var byRole = new Dictionary<string, int>();
        foreach (var role in AppRoles.All)
        {
            var usersInRole = await _userManager.GetUsersInRoleAsync(role);
            byRole[role] = usersInRole.Count;
        }

        return new AdminDashboardVm
        {
            Total = users.Count,
            Actifs = users.Count(u => u.IsActive),
            Desactives = users.Count(u => !u.IsActive),
            ParRole = byRole,
            DerniersComptes = users.Take(10).ToList()
        };
    }

    public async Task<ServiceResult> CreateUserAsync(CreateUserVm vm, string role, string adminUserId)
    {
        if (!AppRoles.All.Contains(role))
            return new ServiceResult(false, "Rôle invalide.");

        var emailError = ValidateInstitutionEmail(vm.Email);
        if (emailError != null) return new ServiceResult(false, emailError);

        if (string.IsNullOrWhiteSpace(vm.Nom) || string.IsNullOrWhiteSpace(vm.Prenom))
            return new ServiceResult(false, "Nom et prénom sont obligatoires.");

        if (string.IsNullOrWhiteSpace(vm.TempPassword))
            return new ServiceResult(false, "Le mot de passe initial est obligatoire.");

        var email = vm.Email.Trim();
        var existing = await _userManager.FindByEmailAsync(email);
        if (existing != null)
            return new ServiceResult(false, "Un compte avec cet email existe déjà.");

        if (role == AppRoles.Etudiant)
        {
            if (string.IsNullOrWhiteSpace(vm.Matricule))
                return new ServiceResult(false, "Le matricule est obligatoire pour un étudiant.");
            var matricule = vm.Matricule.Trim();
            var matriculeExists = await _db.Etudiants.AnyAsync(e => e.Matricule == matricule);
            if (matriculeExists)
                return new ServiceResult(false, "Ce matricule est déjà utilisé.");
        }

        if (!await _roleManager.RoleExistsAsync(role))
            return new ServiceResult(false, $"Le rôle {role} n'existe pas.");

        // Transaction : compte + rôle + entité métier
        await using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                Nom = vm.Nom.Trim(),
                Prenom = vm.Prenom.Trim(),
                EmailConfirmed = true,
                MustChangePassword = true,
                IsActive = true,
                LockoutEnabled = true
            };

            var createResult = await _userManager.CreateAsync(user, vm.TempPassword);
            if (!createResult.Succeeded)
            {
                await tx.RollbackAsync();
                return new ServiceResult(false, string.Join(" | ", createResult.Errors.Select(e => e.Description)));
            }

            var roleResult = await _userManager.AddToRoleAsync(user, role);
            if (!roleResult.Succeeded)
            {
                await tx.RollbackAsync();
                return new ServiceResult(false, string.Join(" | ", roleResult.Errors.Select(e => e.Description)));
            }

            if (role == AppRoles.Enseignant)
            {
                _db.Enseignants.Add(new Enseignant { UserId = user.Id });
            }
            else if (role == AppRoles.Etudiant)
            {
                _db.Etudiants.Add(new Etudiant { UserId = user.Id, Matricule = vm.Matricule!.Trim() });
            }

            await _db.SaveChangesAsync();
            await tx.CommitAsync();

            _logger.LogInformation("Compte créé par admin {AdminId} pour utilisateur {UserIdMasked} rôle {Role}",
                MaskId(adminUserId), MaskId(user.Id), role);

            // Notification après validation transaction ; échec ne détruit pas le compte
            // Remarque 4 : on ne remonte plus l'erreur SMTP à l'utilisateur, on la loggue seulement.
            var notif = await _notification.SendAccountCreatedAsync(
                user.Email!, $"{user.Prenom} {user.Nom}", role, vm.TempPassword);

            if (!notif.Sent)
            {
                _logger.LogWarning(
                    "Compte créé mais notification non envoyée pour {UserIdMasked} (rôle {Role}) : {Message}",
                    MaskId(user.Id), role, notif.Message);
            }

            return new ServiceResult(true);
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            _logger.LogError(ex, "Echec création de compte par admin {AdminId}", MaskId(adminUserId));
            return new ServiceResult(false, "Erreur lors de la création du compte. Aucune donnée n'a été enregistrée.");
        }
    }

    public async Task<ServiceResult> ToggleActivationAsync(string targetUserId, string adminUserId, bool activate)
    {
        var target = await _userManager.FindByIdAsync(targetUserId);
        if (target == null) return new ServiceResult(false, "Compte introuvable.");

        var targetRoles = await _userManager.GetRolesAsync(target);

        // Contrôle du rôle administrateur dans le service
        var isAdminCaller = await IsAdminAsync(adminUserId);
        if (!isAdminCaller) return new ServiceResult(false, "Action réservée à l'administrateur système.");

        if (!activate)
        {
            if (targetUserId == adminUserId)
                return new ServiceResult(false, "Vous ne pouvez pas désactiver votre propre compte.");

            var isTargetAdmin = targetRoles.Contains(AppRoles.AdminSysteme);
            if (isTargetAdmin)
            {
                var admins = await _userManager.GetUsersInRoleAsync(AppRoles.AdminSysteme);
                var otherActiveAdmins = admins.Count(a => a.Id != target.Id && a.IsActive && !IsLockedOut(a));
                if (otherActiveAdmins == 0)
                    return new ServiceResult(false, "Impossible de désactiver le dernier administrateur actif.");
            }

            target.IsActive = false;
            target.LockoutEnd = DateTimeOffset.MaxValue;
            target.LockoutEnabled = true;
        }
        else
        {
            target.IsActive = true;
            target.LockoutEnd = null;
        }

        // Invalider le cookie déjà émis
        await _userManager.UpdateSecurityStampAsync(target);
        var update = await _userManager.UpdateAsync(target);
        if (!update.Succeeded)
            return new ServiceResult(false, string.Join(" | ", update.Errors.Select(e => e.Description)));

        _logger.LogInformation("Compte {TargetIdMasked} {Action} par admin {AdminIdMasked}",
            MaskId(targetUserId), activate ? "réactivé" : "désactivé", MaskId(adminUserId));
        return new ServiceResult(true);
    }

    private async Task<bool> IsAdminAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return false;
        return await _userManager.IsInRoleAsync(user, AppRoles.AdminSysteme);
    }

    private static bool IsLockedOut(ApplicationUser user)
        => user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTimeOffset.UtcNow;

    private static string MaskId(string id)
    {
        if (string.IsNullOrEmpty(id)) return "***";
        return id.Length <= 6 ? "***" : id[..3] + "***" + id[^2..];
    }
}