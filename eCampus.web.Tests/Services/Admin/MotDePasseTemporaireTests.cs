using eCampus.web.Common;
using eCampus.web.Services.Admin;
using eCampus.web.Tests.Infrastructure;

namespace eCampus.web.Tests.Services.Admin;

public class MotDePasseTemporaireTests
{
    private static (CompteService service, NotificationCompteSpy spy) Creer(ServiceTestFactory factory)
    {
        var spy = new NotificationCompteSpy();
        var service = new CompteService(factory.Context, factory.UserManager, factory.RoleManager, spy);
        return (service, spy);
    }

    [Fact]
    public async Task CreerCompte_MarqueLeChangementDeMotDePasseCommeObligatoire()
    {
        using var factory = new ServiceTestFactory();
        await factory.InitialiserRolesAsync();
        var (service, _) = Creer(factory);

        var resultat = await service.CreerEnseignantAsync(
            "Diallo", "Mamadou", "mamadou@saintjeaningenieur.org", "Temporaire@2026!");

        Assert.True(resultat.Succes);

        var compte = await factory.UserManager.FindByIdAsync(resultat.Valeur!);
        Assert.True(compte!.DoitChangerMotDePasse);
    }

    [Fact]
    public async Task CreerCompte_LeMotDePasseEstHasheEnBase()
    {
        using var factory = new ServiceTestFactory();
        await factory.InitialiserRolesAsync();
        var (service, _) = Creer(factory);

        var resultat = await service.CreerEnseignantAsync(
            "Diallo", "Mamadou", "mamadou@saintjeaningenieur.org", "Temporaire@2026!");

        var compte = await factory.UserManager.FindByIdAsync(resultat.Valeur!);

        Assert.NotNull(compte!.PasswordHash);
        Assert.NotEqual("Temporaire@2026!", compte.PasswordHash);
        Assert.DoesNotContain("Temporaire", compte.PasswordHash);
    }

    [Fact]
    public async Task CreerCompte_NotifieLeDestinataireAvecSonRole()
    {
        using var factory = new ServiceTestFactory();
        await factory.InitialiserRolesAsync();
        var (service, spy) = Creer(factory);

        await service.CreerEnseignantAsync(
            "Diallo", "Mamadou", "mamadou@saintjeaningenieur.org", "Temporaire@2026!");

        var appel = Assert.Single(spy.Appels);
        Assert.Equal("mamadou@saintjeaningenieur.org", appel.Destinataire);
        Assert.Equal(Roles.Enseignant, appel.Role);
    }

    [Fact]
    public async Task CreerCompte_EchecNotification_GardeLeCompteEtAvertit()
    {
        using var factory = new ServiceTestFactory();
        await factory.InitialiserRolesAsync();
        var (service, spy) = Creer(factory);
        spy.DoitEchouer = true;

        var resultat = await service.CreerEnseignantAsync(
            "Diallo", "Mamadou", "mamadou@saintjeaningenieur.org", "Temporaire@2026!");

        Assert.True(resultat.Succes);
        Assert.NotNull(resultat.Avertissement);
        Assert.NotNull(await factory.UserManager.FindByIdAsync(resultat.Valeur!));
    }

    [Fact]
    public async Task CreerCompte_Echec_RienNEstNotifie()
    {
        using var factory = new ServiceTestFactory();
        await factory.InitialiserRolesAsync();
        var (service, spy) = Creer(factory);

        await service.CreerEnseignantAsync(
            "Diallo", "Mamadou", "mamadou@gmail.com", "Temporaire@2026!");

        Assert.Empty(spy.Appels);
    }
}