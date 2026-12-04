using eCampus.web.Common;
using eCampus.web.Models.EAcademie;
using eCampus.web.Services.Profil;
using eCampus.web.Tests.Infrastructure;

namespace eCampus.web.Tests.Services.Profil;

public class MotDePasseServiceTests
{
    private const string Temporaire = "Temporaire@2026!";
    private const string Nouveau = "MonChoix@2027!";

    private static async Task<ApplicationUser> CreerUtilisateurAsync(
        ServiceTestFactory factory, bool obligation = true)
    {
        var utilisateur = new ApplicationUser
        {
            UserName = "user@saintjeaningenieur.org",
            Email = "user@saintjeaningenieur.org",
            EmailConfirmed = true,
            Nom = "Diallo",
            Prenom = "Mamadou",
            DoitChangerMotDePasse = obligation
        };

        await factory.UserManager.CreateAsync(utilisateur, Temporaire);
        return utilisateur;
    }

    [Fact]
    public async Task Changer_MotDePasseCorrect_LeveLObligation()
    {
        using var factory = new ServiceTestFactory();
        var utilisateur = await CreerUtilisateurAsync(factory);
        var service = new MotDePasseService(factory.UserManager);

        var resultat = await service.ChangerAsync(utilisateur.Id, Temporaire, Nouveau, Nouveau);

        Assert.True(resultat.Succes);

        var relu = await factory.UserManager.FindByIdAsync(utilisateur.Id);
        Assert.False(relu!.DoitChangerMotDePasse);
    }

    [Fact]
    public async Task Changer_NouveauMotDePassePermetLaConnexion()
    {
        using var factory = new ServiceTestFactory();
        var utilisateur = await CreerUtilisateurAsync(factory);
        var service = new MotDePasseService(factory.UserManager);

        await service.ChangerAsync(utilisateur.Id, Temporaire, Nouveau, Nouveau);

        var relu = await factory.UserManager.FindByIdAsync(utilisateur.Id);
        Assert.True(await factory.UserManager.CheckPasswordAsync(relu!, Nouveau));
        Assert.False(await factory.UserManager.CheckPasswordAsync(relu!, Temporaire));
    }

    [Fact]
    public async Task Changer_MotDePasseActuelFaux_Refuse()
    {
        using var factory = new ServiceTestFactory();
        var utilisateur = await CreerUtilisateurAsync(factory);
        var service = new MotDePasseService(factory.UserManager);

        var resultat = await service.ChangerAsync(utilisateur.Id, "Mauvais@2026!", Nouveau, Nouveau);

        Assert.False(resultat.Succes);

        var relu = await factory.UserManager.FindByIdAsync(utilisateur.Id);
        Assert.True(relu!.DoitChangerMotDePasse);
    }

    [Fact]
    public async Task Changer_ConfirmationDifferente_Refuse()
    {
        using var factory = new ServiceTestFactory();
        var utilisateur = await CreerUtilisateurAsync(factory);
        var service = new MotDePasseService(factory.UserManager);

        var resultat = await service.ChangerAsync(utilisateur.Id, Temporaire, Nouveau, "Autre@2027!");

        Assert.False(resultat.Succes);
        Assert.Contains("confirmation", resultat.MessageErreur, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Changer_ReutiliseLeMotDePasseTemporaire_Refuse()
    {
        using var factory = new ServiceTestFactory();
        var utilisateur = await CreerUtilisateurAsync(factory);
        var service = new MotDePasseService(factory.UserManager);

        var resultat = await service.ChangerAsync(utilisateur.Id, Temporaire, Temporaire, Temporaire);

        Assert.False(resultat.Succes);

        var relu = await factory.UserManager.FindByIdAsync(utilisateur.Id);
        Assert.True(relu!.DoitChangerMotDePasse);
    }

    [Fact]
    public async Task Changer_NouveauTropFaible_RefuseEtGardeLObligation()
    {
        using var factory = new ServiceTestFactory();
        var utilisateur = await CreerUtilisateurAsync(factory);
        var service = new MotDePasseService(factory.UserManager);

        var resultat = await service.ChangerAsync(utilisateur.Id, Temporaire, "abc", "abc");

        Assert.False(resultat.Succes);

        var relu = await factory.UserManager.FindByIdAsync(utilisateur.Id);
        Assert.True(relu!.DoitChangerMotDePasse);
        Assert.True(await factory.UserManager.CheckPasswordAsync(relu, Temporaire));
    }

    [Fact]
    public async Task Changer_CompteInexistant_Refuse()
    {
        using var factory = new ServiceTestFactory();
        var service = new MotDePasseService(factory.UserManager);

        var resultat = await service.ChangerAsync("inexistant", Temporaire, Nouveau, Nouveau);

        Assert.False(resultat.Succes);
    }
}