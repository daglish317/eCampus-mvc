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

    // Crée un compte, attribue le rôle Enseignant et crée l'entité Enseignant liée.
    // Les trois écritures sont atomiques : en cas d'échec, rien n'est conservé.
    public async Task<Resultat<string>> CreerEnseignantAsync(
        string nom, string prenom, string email, string motDePasse)
    {
        // 1. Vérifications avant toute écriture
        if (string.IsNullOrWhiteSpace(nom))
            return Resultat<string>.Echec("Le nom est obligatoire.");

        if (string.IsNullOrWhiteSpace(prenom))
            return Resultat<string>.Echec("Le prénom est obligatoire.");

        if (string.IsNullOrWhiteSpace(email))
            return Resultat<string>.Echec("L'email est obligatoire.");

        // 2. Le rôle doit exister, sinon on créerait un compte sans droits
        if (!await _roleManager.RoleExistsAsync(Roles.Enseignant))
            return Resultat<string>.Echec("Le rôle Enseignant n'est pas configuré.");

        // 3. Unicité de l'email
        var existant = await _userManager.FindByEmailAsync(email);
        if (existant != null)
            return Resultat<string>.Echec("Un compte avec cet email existe déjà.");

        // 4. Transaction : tout ou rien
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

        var attribution = await _userManager.AddToRoleAsync(utilisateur, Roles.Enseignant);
        if (!attribution.Succeeded)
        {
            await transaction.RollbackAsync();
            return Resultat<string>.Echec("L'attribution du rôle Enseignant a échoué.");
        }

        _context.Enseignants.Add(new Enseignant { ApplicationUserId = utilisateur.Id });
        await _context.SaveChangesAsync();

        await transaction.CommitAsync();
        return Resultat<string>.Ok(utilisateur.Id);
    }
}