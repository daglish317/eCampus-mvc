using eCampus.web.Common;
using eCampus.web.Data;
using eCampus.web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace eCampus.web.Services;

public static class SeedData
{
    private const string DefaultPassword = "Campus2026!";

    public static async Task EnsureSeededAsync(IServiceProvider services, IConfiguration config)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await db.Database.MigrateAsync();

        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("SeedData");

        foreach (var role in AppRoles.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var r = await roleManager.CreateAsync(new IdentityRole(role));
                if (!r.Succeeded)
                    throw new InvalidOperationException($"Impossible de créer le rôle {role}: {string.Join(",", r.Errors.Select(e => e.Description))}");
            }
        }

        // --- 1. Administrateur système (compte configuré via appsettings ou défaut) ---
        var adminEmail = config["Seed:AdminEmail"] ?? "admin@saintjeaningenieur.org";
        var adminPassword = config["Seed:AdminPassword"] ?? DefaultPassword;
        var adminNom = config["Seed:AdminNom"] ?? "Admin";
        var adminPrenom = config["Seed:AdminPrenom"] ?? "Système";

        await CreerOuMettreAJourUtilisateur(
            userManager, logger,
            email: adminEmail,
            password: adminPassword,
            nom: adminNom,
            prenom: adminPrenom,
            role: AppRoles.AdminSysteme,
            mustChangePassword: false,
            creerEntite: null);

        // --- 2. Responsable pédagogique ---
        await CreerOuMettreAJourUtilisateur(
            userManager, logger,
            email: "responsable@saintjeaningenieur.org",
            password: DefaultPassword,
            nom: "Durand",
            prenom: "Claire",
            role: AppRoles.ResponsablePedagogique,
            mustChangePassword: true,
            creerEntite: null);

        // --- 3. Enseignant (avec entité Enseignant liée) ---
        await CreerOuMettreAJourUtilisateur(
            userManager, logger,
            email: "enseignant@saintjeaningenieur.org",
            password: DefaultPassword,
            nom: "Moreau",
            prenom: "Thomas",
            role: AppRoles.Enseignant,
            mustChangePassword: true,
            creerEntite: async (u) =>
            {
                if (db.Enseignants.Any(e => e.UserId == u.Id)) return;
                db.Enseignants.Add(new Enseignant { UserId = u.Id });
                await db.SaveChangesAsync();
                logger.LogInformation("Entité Enseignant créée pour {Email}", u.Email);
            });

        // --- 4. Étudiant (avec entité Etudiant liée + matricule) ---
        await CreerOuMettreAJourUtilisateur(
            userManager, logger,
            email: "etudiant@saintjeaningenieur.org",
            password: DefaultPassword,
            nom: "Petit",
            prenom: "Lucie",
            role: AppRoles.Etudiant,
            mustChangePassword: true,
            creerEntite: async (u) =>
            {
                if (db.Etudiants.Any(e => e.UserId == u.Id)) return;
                db.Etudiants.Add(new Etudiant { UserId = u.Id, Matricule = "ETU2026001" });
                await db.SaveChangesAsync();
                logger.LogInformation("Entité Etudiant créée pour {Email} (Matricule ETU2026001)", u.Email);
            });

        logger.LogInformation("Seed des 4 comptes terminés.");
    }

    private static async Task CreerOuMettreAJourUtilisateur(
        UserManager<ApplicationUser> userManager,
        ILogger logger,
        string email,
        string password,
        string nom,
        string prenom,
        string role,
        bool mustChangePassword,
        Func<ApplicationUser, Task>? creerEntite)
    {
        if (!email.EndsWith(AppConstants.AllowedEmailDomain, StringComparison.OrdinalIgnoreCase))
        {
            logger.LogWarning("Utilisateur {Email} ignoré: le domaine institutionnel est requis.", email);
            return;
        }

        var existing = await userManager.FindByEmailAsync(email);
        if (existing != null)
        {
            logger.LogInformation("Compte {Email} déjà existant (rôle {Role}).", email, role);
            if (creerEntite != null) await creerEntite(existing);
            return;
        }

        var user = new ApplicationUser
        {
            UserName = email.Trim(),
            Email = email.Trim(),
            Nom = nom,
            Prenom = prenom,
            EmailConfirmed = true,
            MustChangePassword = mustChangePassword,
            IsActive = true,
            LockoutEnabled = true
        };

        var create = await userManager.CreateAsync(user, password);
        if (!create.Succeeded)
            throw new InvalidOperationException($"Impossible de créer {email}: {string.Join(",", create.Errors.Select(e => e.Description))}");

        await userManager.AddToRoleAsync(user, role);
        logger.LogInformation("Compte {Email} créé (rôle {Role}, changement mot de passe: {Mdp}).", email, role, mustChangePassword);

        if (creerEntite != null) await creerEntite(user);
    }
}
