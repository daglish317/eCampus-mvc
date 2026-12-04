using eCampus.web.Common;
using eCampus.web.Services.Admin;
using eCampus.web.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace eCampus.web.Tests.Services.Admin;

public class CompteServiceTests
{
    private static CompteService CreerService(ServiceTestFactory factory)
        => new(factory.Context, factory.UserManager, factory.RoleManager, new NotificationCompteSpy());

    // ---------- Enseignant ----------

    [Fact]
    public async Task CreerEnseignant_Succes_CreeLeCompteLeRoleEtLEntite()
    {
        using var factory = new ServiceTestFactory();
        await factory.InitialiserRolesAsync();
        var service = CreerService(factory);

        var resultat = await service.CreerEnseignantAsync(
            "Diallo", "Mamadou", "mamadou@saintjeaningenieur.org", "Enseignant@2026!");

        Assert.True(resultat.Succes);

        using var verification = factory.NouveauContexte();
        var compte = await verification.Users.SingleAsync(u => u.Email == "mamadou@saintjeaningenieur.org");
        Assert.Equal("Diallo", compte.Nom);

        var roles = await factory.UserManager.GetRolesAsync(compte);
        Assert.Contains(Roles.Enseignant, roles);

        Assert.True(await verification.Enseignants.AnyAsync(e => e.ApplicationUserId == compte.Id));
    }

    [Fact]
    public async Task CreerEnseignant_EmailDejaUtilise_RefuseSansRienCreer()
    {
        using var factory = new ServiceTestFactory();
        await factory.InitialiserRolesAsync();
        var service = CreerService(factory);

        await service.CreerEnseignantAsync("Diallo", "Mamadou", "duplique@saintjeaningenieur.org", "Enseignant@2026!");
        var resultat = await service.CreerEnseignantAsync(
            "Autre", "Personne", "duplique@saintjeaningenieur.org", "Enseignant@2026!");

        Assert.False(resultat.Succes);

        using var verification = factory.NouveauContexte();
        Assert.Equal(1, await verification.Users.CountAsync());
        Assert.Equal(1, await verification.Enseignants.CountAsync());
    }

    [Fact]
    public async Task CreerEnseignant_RoleAbsent_RefuseSansCreerDeCompte()
    {
        using var factory = new ServiceTestFactory();
        var service = CreerService(factory);

        var resultat = await service.CreerEnseignantAsync(
            "Diallo", "Mamadou", "mamadou@saintjeaningenieur.org", "Enseignant@2026!");

        Assert.False(resultat.Succes);

        using var verification = factory.NouveauContexte();
        Assert.Empty(await verification.Users.ToListAsync());
    }

    [Fact]
    public async Task CreerEnseignant_MotDePasseTropFaible_NeLaisseAucunCompte()
    {
        using var factory = new ServiceTestFactory();
        await factory.InitialiserRolesAsync();
        var service = CreerService(factory);

        var resultat = await service.CreerEnseignantAsync(
            "Diallo", "Mamadou", "mamadou@saintjeaningenieur.org", "abc");

        Assert.False(resultat.Succes);

        using var verification = factory.NouveauContexte();
        Assert.Empty(await verification.Users.ToListAsync());
        Assert.Empty(await verification.Enseignants.ToListAsync());
    }

    [Fact]
    public async Task CreerEnseignant_EchecCreationEnseignant_AnnuleAussiLeCompte()
    {
        using var factory = new ServiceTestFactory();
        await factory.InitialiserRolesAsync();
        var service = CreerService(factory);

        await factory.Context.Database.ExecuteSqlRawAsync("DROP TABLE Enseignants;");

        await Assert.ThrowsAnyAsync<Exception>(() => service.CreerEnseignantAsync(
            "Diallo", "Mamadou", "mamadou@saintjeaningenieur.org", "Enseignant@2026!"));

        using var verification = factory.NouveauContexte();
        Assert.Empty(await verification.Users.ToListAsync());
        Assert.Empty(await verification.UserRoles.ToListAsync());
    }

    // ---------- Domaine obligatoire ----------

    [Fact]
    public async Task CreerEnseignant_EmailHorsDomaine_Refuse()
    {
        using var factory = new ServiceTestFactory();
        await factory.InitialiserRolesAsync();
        var service = CreerService(factory);

        var resultat = await service.CreerEnseignantAsync(
            "Diallo", "Mamadou", "mamadou@gmail.com", "Enseignant@2026!");

        Assert.False(resultat.Succes);
        Assert.Contains(ReglesCompte.DomaineEmail, resultat.MessageErreur);

        using var verification = factory.NouveauContexte();
        Assert.Empty(await verification.Users.ToListAsync());
    }

    [Fact]
    public async Task CreerEnseignant_DomaineEnMajuscules_Accepte()
    {
        using var factory = new ServiceTestFactory();
        await factory.InitialiserRolesAsync();
        var service = CreerService(factory);

        var resultat = await service.CreerEnseignantAsync(
            "Diallo", "Mamadou", "mamadou@SAINTJEANINGENIEUR.ORG", "Enseignant@2026!");

        Assert.True(resultat.Succes);
    }

    [Fact]
    public async Task CreerEnseignant_DomaineSansPartieLocale_Refuse()
    {
        using var factory = new ServiceTestFactory();
        await factory.InitialiserRolesAsync();
        var service = CreerService(factory);

        var resultat = await service.CreerEnseignantAsync(
            "Diallo", "Mamadou", ReglesCompte.DomaineEmail, "Enseignant@2026!");

        Assert.False(resultat.Succes);
    }

    // ---------- Responsable pédagogique ----------

    [Fact]
    public async Task CreerResponsable_Succes_CreeLeCompteEtLeRole()
    {
        using var factory = new ServiceTestFactory();
        await factory.InitialiserRolesAsync();
        var service = CreerService(factory);

        var resultat = await service.CreerResponsablePedagogiqueAsync(
            "Sow", "Aminata", "aminata@saintjeaningenieur.org", "Responsable@2026!");

        Assert.True(resultat.Succes);

        using var verification = factory.NouveauContexte();
        var compte = await verification.Users.SingleAsync(u => u.Email == "aminata@saintjeaningenieur.org");

        var roles = await factory.UserManager.GetRolesAsync(compte);
        Assert.Contains(Roles.ResponsablePedagogique, roles);
    }

    [Fact]
    public async Task CreerResponsable_NeCreePasDEntiteEnseignant()
    {
        using var factory = new ServiceTestFactory();
        await factory.InitialiserRolesAsync();
        var service = CreerService(factory);

        await service.CreerResponsablePedagogiqueAsync(
            "Sow", "Aminata", "aminata@saintjeaningenieur.org", "Responsable@2026!");

        using var verification = factory.NouveauContexte();
        Assert.Empty(await verification.Enseignants.ToListAsync());
    }

    [Fact]
    public async Task CreerResponsable_EmailDejaUtilise_Refuse()
    {
        using var factory = new ServiceTestFactory();
        await factory.InitialiserRolesAsync();
        var service = CreerService(factory);

        await service.CreerResponsablePedagogiqueAsync(
            "Sow", "Aminata", "duplique@saintjeaningenieur.org", "Responsable@2026!");
        var resultat = await service.CreerResponsablePedagogiqueAsync(
            "Autre", "Personne", "duplique@saintjeaningenieur.org", "Responsable@2026!");

        Assert.False(resultat.Succes);

        using var verification = factory.NouveauContexte();
        Assert.Equal(1, await verification.Users.CountAsync());
    }

    [Fact]
    public async Task CreerResponsable_RoleAbsent_RefuseSansCreerDeCompte()
    {
        using var factory = new ServiceTestFactory();
        var service = CreerService(factory);

        var resultat = await service.CreerResponsablePedagogiqueAsync(
            "Sow", "Aminata", "aminata@saintjeaningenieur.org", "Responsable@2026!");

        Assert.False(resultat.Succes);

        using var verification = factory.NouveauContexte();
        Assert.Empty(await verification.Users.ToListAsync());
    }

    [Fact]
    public async Task CreerResponsable_MotDePasseTropFaible_NeLaisseAucunCompte()
    {
        using var factory = new ServiceTestFactory();
        await factory.InitialiserRolesAsync();
        var service = CreerService(factory);

        var resultat = await service.CreerResponsablePedagogiqueAsync(
            "Sow", "Aminata", "aminata@saintjeaningenieur.org", "abc");

        Assert.False(resultat.Succes);

        using var verification = factory.NouveauContexte();
        Assert.Empty(await verification.Users.ToListAsync());
    }

    [Fact]
    public async Task CreerResponsable_EmailHorsDomaine_Refuse()
    {
        using var factory = new ServiceTestFactory();
        await factory.InitialiserRolesAsync();
        var service = CreerService(factory);

        var resultat = await service.CreerResponsablePedagogiqueAsync(
            "Sow", "Aminata", "aminata@yahoo.fr", "Responsable@2026!");

        Assert.False(resultat.Succes);
    }
}