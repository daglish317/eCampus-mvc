using eCampus.web.Common;
using eCampus.web.Data;
using eCampus.web.Models.EAcademie;
using Microsoft.AspNetCore.Identity;

namespace eCampus.web.Services.Admin;

public class CompteService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public CompteService(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        _context = context;
        _userManager = userManager;
        _roleManager = roleManager;
    }

    // Crée un compte enseignant et l'entité Enseignant liée, de façon atomique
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

    // Crée un compte responsable pédagogique. Aucune entité métier n'y est rattachée.
    public Task<Resultat<string>> CreerResponsablePedagogiqueAsync(
        string nom, string prenom, string email, string motDePasse)
    {
        return CreerCompteAvecRoleAsync(nom, prenom, email, motDePasse, Roles.ResponsablePedagogique);
    }

    // Cœur commun : validations, transaction, création du compte, attribution du rôle,
    // puis éventuellement des entités métier supplémentaires.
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

        if (!await _roleManager.RoleExistsAsync(role))
            return Resultat<string>.Echec($"Le rôle {role} n'est pas configuré.");

        var existant = await _userManager.FindByEmailAsync(email);
        if (existant != null)
            return Resultat<string>.Echec("Un compte avec cet email existe déjà.");

        await using var transaction = await _context.Database.BeginTransactionAsync();

        var utilisateur = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            Nom = nom.Trim(),
            Prenom = prenom.Trim()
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

        // Entités métier additionnelles, dans la même transaction
        if (completer != null)
            await completer(utilisateur.Id);

        await transaction.CommitAsync();
        return Resultat<string>.Ok(utilisateur.Id);
    }
}