using System.Reflection;
using eCampus.web.Areas.ETextBook.Controllers;
using eCampus.web.Common;
using eCampus.web.Controllers;
using eCampus.web.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eCampus.web.Tests.Securite;

public class AutorisationsTests
{
    private static readonly Assembly AssemblyWeb = typeof(ApplicationDbContext).Assembly;

    private static IEnumerable<Type> TousLesControleurs()
        => AssemblyWeb.GetTypes()
            .Where(t => typeof(Controller).IsAssignableFrom(t) && !t.IsAbstract && t.IsPublic);

    private static IEnumerable<MethodInfo> ActionsPost(Type controleur)
        => controleur.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(m => m.GetCustomAttribute<HttpPostAttribute>() is not null);

    // ---------- Rôles par espace ----------

    [Theory]
    [InlineData(typeof(CahiersController), Roles.Enseignant)]
    [InlineData(typeof(ValidationController), Roles.ResponsablePedagogique)]
    [InlineData(typeof(SuiviController), Roles.ResponsablePedagogique)]
    [InlineData(typeof(AccountsController), Roles.AdministrateurSysteme)]
    [InlineData(typeof(AffectationsController), Roles.ResponsablePedagogique)]
        [InlineData(typeof(ConsultationController), Roles.Etudiant)]
    public void Controleur_EstRestreintAuBonRole(Type controleur, string roleAttendu)
    {
        var attribut = controleur.GetCustomAttribute<AuthorizeAttribute>();

        Assert.NotNull(attribut);
        Assert.Equal(roleAttendu, attribut!.Roles);
    }

    [Theory]
    [InlineData(nameof(DashboardController.Admin), Roles.AdministrateurSysteme)]
    [InlineData(nameof(DashboardController.Responsable), Roles.ResponsablePedagogique)]
    [InlineData(nameof(DashboardController.Enseignant), Roles.Enseignant)]
    public void Dashboard_ChaqueEspacePorteSonRole(string action, string roleAttendu)
    {
        var methode = typeof(DashboardController).GetMethod(action);

        Assert.NotNull(methode);
        var attribut = methode!.GetCustomAttribute<AuthorizeAttribute>();

        Assert.NotNull(attribut);
        Assert.Equal(roleAttendu, attribut!.Roles);
    }

        [Fact]
    public void Dashboard_Index_ExigeUneAuthentification()
    {
        var methode = typeof(DashboardController).GetMethod(nameof(DashboardController.Index));
        Assert.NotNull(methode);

        // La protection peut venir de la méthode OU de la classe : les deux sont valides
        var surMethode = methode!.GetCustomAttribute<AuthorizeAttribute>();
        var surClasse = typeof(DashboardController).GetCustomAttribute<AuthorizeAttribute>();

        Assert.True(surMethode is not null || surClasse is not null,
            "Dashboard.Index doit exiger une authentification, par la méthode ou par la classe.");
    }

    [Fact]
    public void Profil_ExigeUneAuthentification()
    {
        Assert.NotNull(typeof(ProfilController).GetCustomAttribute<AuthorizeAttribute>());
    }

    // ---------- Garde-fous globaux ----------

    [Fact]
    public void AucunControleur_NEstOuvertAnonymement()
    {
        var ouverts = TousLesControleurs()
            .Where(t => t.GetCustomAttribute<AllowAnonymousAttribute>() is not null)
            .Select(t => t.Name)
            .ToList();

        Assert.Empty(ouverts);
    }

    [Fact]
    public void ToutesLesActionsPost_ExigentUnJetonAntiforgery()
    {
        var manquants = new List<string>();

        foreach (var controleur in TousLesControleurs())
        {
            // Un [ValidateAntiForgeryToken] au niveau classe couvre toutes ses actions
            var couvertParClasse = controleur.GetCustomAttribute<ValidateAntiForgeryTokenAttribute>() is not null
                || controleur.GetCustomAttribute<AutoValidateAntiforgeryTokenAttribute>() is not null;

            foreach (var action in ActionsPost(controleur))
            {
                var protege = couvertParClasse
                    || action.GetCustomAttribute<ValidateAntiForgeryTokenAttribute>() is not null
                    || action.GetCustomAttribute<IgnoreAntiforgeryTokenAttribute>() is not null;

                if (!protege)
                    manquants.Add($"{controleur.Name}.{action.Name}");
            }
        }

        Assert.True(manquants.Count == 0,
            "POST sans protection antiforgery : " + string.Join(", ", manquants));
    }

    [Fact]
    public void LesEspacesSensibles_NeSontPasAccessiblesSansRole()
    {
        Type[] sensibles =
        [
            typeof(CahiersController),
            typeof(ValidationController),
            typeof(SuiviController),
            typeof(AccountsController)
        ];

        foreach (var controleur in sensibles)
        {
            var attribut = controleur.GetCustomAttribute<AuthorizeAttribute>();

            Assert.NotNull(attribut);
            Assert.False(string.IsNullOrWhiteSpace(attribut!.Roles),
                $"{controleur.Name} doit préciser un rôle, pas seulement une authentification.");
        }
    }

        [Fact]
    public void TousLesControleursSaufAccueil_ExigentUneAuthentification()
    {
        // HomeController est volontairement public : page d'accueil des visiteurs
        string[] publicsAutorises = ["HomeController"];

        var ouverts = TousLesControleurs()
            .Where(t => !publicsAutorises.Contains(t.Name))
            .Where(t => t.GetCustomAttribute<AuthorizeAttribute>() is null)
            .Select(t => t.Name)
            .ToList();

        Assert.True(ouverts.Count == 0,
            "Contrôleurs sans [Authorize] au niveau classe : " + string.Join(", ", ouverts));
    }
}