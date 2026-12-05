using eCampus.web.Common;
using eCampus.web.Data;
using eCampus.web.Models.EAcademie;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace eCampus.web.Services.Admin;

public class CompteService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly INotificationCompteService _notification;

    public CompteService(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        INotificationCompteService notification)
    {
        _context = context;
        _userManager = userManager;
        _roleManager = roleManager;
        _notification = notification;
    }

    // ---------- Création ----------

    public Task<Resultat<string>> CreerEnseignantAsync(
        string nom, string prenom, string email, string motDePasse)
    {
        return CreerCompteAvecRoleAsync(nom, prenom, email, motDePasse, Roles.Enseignant,
            async userId =>
            {
                _context.Enseignants.Add(new Enseignant { ApplicationUserId = userId });
                await _context.SaveChangesAsync();
            });
    }

    public Task<Resultat<string>> CreerResponsablePedagogiqueAsync(
        string nom, string prenom, string email, string motDePasse)
    {
        return CreerCompteAvecRoleAsync(nom, prenom, email, motDePasse, Roles.ResponsablePedagogique);
    }

    public async Task<Resultat<string>> CreerEtudiantAsync(
        string nom, string prenom, string email, string motDePasse, string matricule)
    {
        if (string.IsNullOrWhiteSpace(matricule))
            return Resultat<string>.Echec("Le matricule est obligatoire.");

        var matriculeNettoye = matricule.Trim();

        // RG06.1 : matricule unique. On vérifie avant pour un message clair.
        if (await _context.Etudiants.AnyAsync(e => e.Matricule == matriculeNettoye))
            return Resultat<string>.Echec("Un étudiant avec ce matricule existe déjà.");

        return await CreerCompteAvecRoleAsync(nom, prenom, email, motDePasse, Roles.Etudiant,
            async userId =>
            {
                _context.Etudiants.Add(new Etudiant
                {
                    ApplicationUserId = userId,
                    Matricule = matriculeNettoye,
                    Nom = nom.Trim(),
                    Prenom = prenom.Trim()
                });
                await _context.SaveChangesAsync();
            });
    }

    // ---------- Consultation ----------

    public async Task<IReadOnlyList<LigneCompte>> ListerComptesAsync()
    {
        var comptes = await _context.Users.AsNoTracking()
            .OrderBy(u => u.Nom)
            .ThenBy(u => u.Prenom)
            .ToListAsync();

        var identifiants = comptes.Select(c => c.Id).ToList();

        var liaisons = await (
            from liaison in _context.UserRoles.AsNoTracking()
            join role in _context.Roles.AsNoTracking() on liaison.RoleId equals role.Id
            where identifiants.Contains(liaison.UserId)
            select new { liaison.UserId, NomRole = role.Name! }
        ).ToListAsync();

        var rolesParCompte = liaisons
            .GroupBy(l => l.UserId)
            .ToDictionary(g => g.Key, g => (IReadOnlyList<string>)g.Select(l => l.NomRole).ToList());

        var maintenant = DateTimeOffset.UtcNow;

        return comptes.Select(c => new LigneCompte
        {
            Id = c.Id,
            Email = c.Email ?? string.Empty,
            Nom = c.Nom ?? string.Empty,
            Prenom = c.Prenom ?? string.Empty,
            Roles = rolesParCompte.TryGetValue(c.Id, out var roles) ? roles : [],
            EstVerrouille = c.LockoutEnd.HasValue && c.LockoutEnd.Value > maintenant
        }).ToList();
    }

    // ---------- Activation / désactivation ----------

    public async Task<Resultat> DesactiverAsync(string userIdCible, string userIdActeur)
    {
        var acteur = await _userManager.FindByIdAsync(userIdActeur);
        if (acteur is null || !await _userManager.IsInRoleAsync(acteur, Roles.AdministrateurSysteme))
            return Resultat.Echec("Seul un administrateur système peut gérer les comptes.");

        if (userIdCible == userIdActeur)
            return Resultat.Echec("Vous ne pouvez pas désactiver votre propre compte.");

        var cible = await _userManager.FindByIdAsync(userIdCible);
        if (cible is null)
            return Resultat.Echec("Le compte est introuvable.");

        if (await _userManager.IsInRoleAsync(cible, Roles.AdministrateurSysteme))
        {
            var administrateurs = await _userManager.GetUsersInRoleAsync(Roles.AdministrateurSysteme);
            var maintenant = DateTimeOffset.UtcNow;
            var actifs = administrateurs.Count(a => !a.LockoutEnd.HasValue || a.LockoutEnd.Value <= maintenant);

            if (actifs <= 1)
                return Resultat.Echec("Impossible de désactiver le dernier administrateur actif.");
        }

        await _userManager.SetLockoutEnabledAsync(cible, true);
        await _userManager.SetLockoutEndDateAsync(cible, DateTimeOffset.UtcNow.AddYears(100));
        await _userManager.UpdateSecurityStampAsync(cible);

        return Resultat.Ok();
    }

    public async Task<Resultat> ReactiverAsync(string userId, string userIdActeur)
    {
        var acteur = await _userManager.FindByIdAsync(userIdActeur);
        if (acteur is null || !await _userManager.IsInRoleAsync(acteur, Roles.AdministrateurSysteme))
            return Resultat.Echec("Seul un administrateur système peut gérer les comptes.");

        var cible = await _userManager.FindByIdAsync(userId);
        if (cible is null)
            return Resultat.Echec("Le compte est introuvable.");

        await _userManager.SetLockoutEndDateAsync(cible, null);
        await _userManager.ResetAccessFailedCountAsync(cible);
        await _userManager.UpdateSecurityStampAsync(cible);

        return Resultat.Ok();
    }

    // ---------- Cœur commun de création ----------

    private async Task<Resultat<string>> CreerCompteAvecRoleAsync(
        string nom,
        string prenom,
        string email,
        string motDePasse,
        string role,
        Func<string, Task>? completer = null)
    {
        if (string.IsNullOrWhiteSpace(nom))
            return Resultat<string>.Echec("Le nom est obligatoire.");

        if (string.IsNullOrWhiteSpace(prenom))
            return Resultat<string>.Echec("Le prénom est obligatoire.");

        if (string.IsNullOrWhiteSpace(email))
            return Resultat<string>.Echec("L'email est obligatoire.");

        if (!ReglesCompte.EmailAutorise(email))
            return Resultat<string>.Echec($"L'email doit se terminer par {ReglesCompte.DomaineEmail}.");

        if (!await _roleManager.RoleExistsAsync(role))
            return Resultat<string>.Echec($"Le rôle {role} n'est pas configuré.");

        var adresse = email.Trim();

        var existant = await _userManager.FindByEmailAsync(adresse);
        if (existant != null)
            return Resultat<string>.Echec("Un compte avec cet email existe déjà.");

        await using var transaction = await _context.Database.BeginTransactionAsync();

        var utilisateur = new ApplicationUser
        {
            UserName = adresse,
            Email = adresse,
            EmailConfirmed = true,
            Nom = nom.Trim(),
            Prenom = prenom.Trim(),
            LockoutEnabled = true,
            DoitChangerMotDePasse = true
        };

        var creation = await _userManager.CreateAsync(utilisateur, motDePasse);
        if (!creation.Succeeded)
        {
            await transaction.RollbackAsync();
            return Resultat<string>.Echec(creation.Errors.Select(e => e.Description).ToList());
        }

        var attribution = await _userManager.AddToRoleAsync(utilisateur, role);
        if (!attribution.Succeeded)
        {
            await transaction.RollbackAsync();
            return Resultat<string>.Echec($"L'attribution du rôle {role} a échoué.");
        }

        if (completer != null)
            await completer(utilisateur.Id);

        await transaction.CommitAsync();

        try
        {
            var envoi = await _notification.EnvoyerIdentifiantsAsync(
                adresse, utilisateur.Prenom!, utilisateur.Nom!, role, motDePasse);

            if (!envoi.Succes)
                return Resultat<string>.OkAvecAvertissement(utilisateur.Id,
                    "Le compte est créé, mais la notification n'a pas pu être envoyée. Transmettez les identifiants manuellement.");
        }
        catch (Exception)
        {
            return Resultat<string>.OkAvecAvertissement(utilisateur.Id,
                "Le compte est créé, mais la notification a échoué. Transmettez les identifiants manuellement.");
        }

        return Resultat<string>.Ok(utilisateur.Id);
    }
}