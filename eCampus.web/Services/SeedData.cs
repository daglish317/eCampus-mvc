using eCampus.web.Common;
using eCampus.web.Data;
using eCampus.web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace eCampus.web.Services;

public static class SeedData
{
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

        var adminEmail = config["Seed:AdminEmail"];
        var adminPassword = config["Seed:AdminPassword"];
        var adminNom = config["Seed:AdminNom"] ?? "Admin";
        var adminPrenom = config["Seed:AdminPrenom"] ?? "Systeme";

        if (string.IsNullOrWhiteSpace(adminEmail) || string.IsNullOrWhiteSpace(adminPassword))
        {
            logger.LogWarning("Seed admin non configuré (Seed:AdminEmail/Seed:AdminPassword). Aucun compte admin créé.");
            return;
        }

        if (!adminEmail.EndsWith(AppConstants.AllowedEmailDomain, StringComparison.OrdinalIgnoreCase))
        {
            logger.LogWarning("Seed admin ignoré: l'email ne respecte pas le domaine institutionnel.");
            return;
        }

        var existing = await userManager.FindByEmailAsync(adminEmail);
        if (existing == null)
        {
            var admin = new ApplicationUser
            {
                UserName = adminEmail.Trim(),
                Email = adminEmail.Trim(),
                Nom = adminNom,
                Prenom = adminPrenom,
                EmailConfirmed = true,
                MustChangePassword = false, // seed initial: admin choisi par config
                IsActive = true,
                LockoutEnabled = true
            };
            var create = await userManager.CreateAsync(admin, adminPassword);
            if (!create.Succeeded)
                throw new InvalidOperationException("Impossible de créer l'admin seed: " + string.Join(",", create.Errors.Select(e => e.Description)));

            await userManager.AddToRoleAsync(admin, AppRoles.AdminSysteme);
            logger.LogInformation("Compte admin seed créé.");
        }
    }
}
