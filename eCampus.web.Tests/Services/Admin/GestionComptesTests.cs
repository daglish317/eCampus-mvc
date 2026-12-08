using eCampus.web.Common;
using eCampus.web.Models.EAcademie;
using eCampus.web.Services.Admin;
using eCampus.web.Tests.Infrastructure;

namespace eCampus.web.Tests.Services.Admin;

public class GestionComptesTests
{
    private static CompteService CreerService(ServiceTestFactory factory)
        => new(factory.Context, factory.UserManager, factory.RoleManager, new NotificationCompteSpy());

    private static async Task<ApplicationUser> CreerAdministrateurAsync(
        ServiceTestFactory factory, string email = "admin@saintjeaningenieur.org")
    {
        var admin = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            Nom = "Système",
            Prenom = "Administrateur",
            LockoutEnabled = true
        };

        await factory.UserManager.CreateAsync(admin, "Admin@2026!");
        await factory.UserManager.AddToRoleAsync(admin, Roles.AdministrateurSysteme);
        return admin;
    }

    [Fact]
    public async Task ListerComptes_RetourneLesComptesAvecLeursRoles()
    {
        using var factory = new ServiceTestFactory();
        await factory.InitialiserRolesAsync();
        var service = CreerService(factory);

        await service.CreerEnseignantAsync("Diallo", "Mamadou", "ens@saintjeaningenieur.org", "Enseignant@2026!");
        await service.CreerResponsablePedagogiqueAsync("Sow", "Aminata", "resp@saintjeaningenieur.org", "Responsable@2026!");

        var comptes = await service.ListerComptesAsync();

        Assert.Equal(2, comptes.Count);
        Assert.Contains(comptes, c => c.Email == "ens@saintjeaningenieur.org" && c.Roles.Contains(Roles.Enseignant));
        Assert.Contains(comptes, c => c.Email == "resp@saintjeaningenieur.org" && c.Roles.Contains(Roles.ResponsablePedagogique));
        Assert.All(comptes, c => Assert.False(c.EstVerrouille));
    }

    [Fact]
    public async Task Desactiver_CompteExistant_VerrouilleSansSupprimer()
    {
        using var factory = new ServiceTestFactory();
        await factory.InitialiserRolesAsync();
        var service = CreerService(factory);
        var admin = await CreerAdministrateurAsync(factory);

        var creation = await service.CreerEnseignantAsync(
            "Diallo", "Mamadou", "ens@saintjeaningenieur.org", "Enseignant@2026!");

        var resultat = await service.DesactiverAsync(creation.Valeur!, admin.Id);

        Assert.True(resultat.Succes);

        var comptes = await service.ListerComptesAsync();
        Assert.True(comptes.Single(c => c.Email == "ens@saintjeaningenieur.org").EstVerrouille);

        // Le compte existe toujours : aucune suppression physique
        Assert.NotNull(await factory.UserManager.FindByIdAsync(creation.Valeur!));
    }

    [Fact]
    public async Task Desactiver_ActeurNonAdministrateur_Refuse()
    {
        using var factory = new ServiceTestFactory();
        await factory.InitialiserRolesAsync();
        var service = CreerService(factory);
        var enseignant = await factory.CreerEnseignantAsync();
        var autre = await factory.CreerEnseignantAsync("autre@saintjeaningenieur.org", "Autre", "Prof");

        var resultat = await service.DesactiverAsync(autre.ApplicationUserId, enseignant.ApplicationUserId);

        Assert.False(resultat.Succes);

        var comptes = await service.ListerComptesAsync();
        Assert.All(comptes, c => Assert.False(c.EstVerrouille));
    }

    [Fact]
    public async Task Desactiver_SoiMeme_Refuse()
    {
        using var factory = new ServiceTestFactory();
        await factory.InitialiserRolesAsync();
        var service = CreerService(factory);
        var admin = await CreerAdministrateurAsync(factory);

        var resultat = await service.DesactiverAsync(admin.Id, admin.Id);

        Assert.False(resultat.Succes);
    }

    [Fact]
    public async Task Desactiver_DernierAdministrateurActif_Refuse()
    {
        using var factory = new ServiceTestFactory();
        await factory.InitialiserRolesAsync();
        var service = CreerService(factory);
        var premier = await CreerAdministrateurAsync(factory);
        var second = await CreerAdministrateurAsync(factory, "second@saintjeaningenieur.org");

        // Deux admins actifs : le premier peut désactiver le second
        var premiereDesactivation = await service.DesactiverAsync(second.Id, premier.Id);
        Assert.True(premiereDesactivation.Succes);

        // Il ne reste qu'un admin actif : le second ne peut pas le verrouiller
        var tentative = await service.DesactiverAsync(premier.Id, second.Id);

        Assert.False(tentative.Succes);
        Assert.Contains("dernier administrateur", tentative.MessageErreur);

        var comptes = await service.ListerComptesAsync();
        Assert.False(comptes.Single(c => c.Email == "admin@saintjeaningenieur.org").EstVerrouille);
    }

    [Fact]
    public async Task Reactiver_CompteVerrouille_Deverrouille()
    {
        using var factory = new ServiceTestFactory();
        await factory.InitialiserRolesAsync();
        var service = CreerService(factory);
        var admin = await CreerAdministrateurAsync(factory);
        var creation = await service.CreerEnseignantAsync(
            "Diallo", "Mamadou", "ens@saintjeaningenieur.org", "Enseignant@2026!");

        await service.DesactiverAsync(creation.Valeur!, admin.Id);
        var resultat = await service.ReactiverAsync(creation.Valeur!, admin.Id);

        Assert.True(resultat.Succes);

        var comptes = await service.ListerComptesAsync();
        Assert.False(comptes.Single(c => c.Email == "ens@saintjeaningenieur.org").EstVerrouille);
    }

    [Fact]
    public async Task Reactiver_ActeurNonAdministrateur_Refuse()
    {
        using var factory = new ServiceTestFactory();
        await factory.InitialiserRolesAsync();
        var service = CreerService(factory);
        var admin = await CreerAdministrateurAsync(factory);
        var enseignant = await factory.CreerEnseignantAsync();
        var creation = await service.CreerEnseignantAsync(
            "Cible", "Personne", "cible@saintjeaningenieur.org", "Enseignant@2026!");

        await service.DesactiverAsync(creation.Valeur!, admin.Id);
        var resultat = await service.ReactiverAsync(creation.Valeur!, enseignant.ApplicationUserId);

        Assert.False(resultat.Succes);

        var comptes = await service.ListerComptesAsync();
        Assert.True(comptes.Single(c => c.Email == "cible@saintjeaningenieur.org").EstVerrouille);
    }

    [Fact]
    public async Task Desactiver_CompteInexistant_Refuse()
    {
        using var factory = new ServiceTestFactory();
        await factory.InitialiserRolesAsync();
        var service = CreerService(factory);
        var admin = await CreerAdministrateurAsync(factory);

        var resultat = await service.DesactiverAsync("identifiant-inexistant", admin.Id);

        Assert.False(resultat.Succes);
    }
}