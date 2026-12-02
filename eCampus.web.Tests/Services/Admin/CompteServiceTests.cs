using eCampus.web.Common;
using eCampus.web.Services.Admin;
using eCampus.web.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace eCampus.web.Tests.Services.Admin;

public class CompteServiceTests
{
    private static CompteService CreerService(ServiceTestFactory factory)
        => new(factory.Context, factory.UserManager, factory.RoleManager);

    // ---------- Enseignant ----------

    [Fact]
    public async Task CreerEnseignant_Succes_CreeLeCompteLeRoleEtLEntite()
    {
        using var factory = new ServiceTestFactory();
        await factory.InitialiserRolesAsync();
        var service = CreerService(factory);

        var resultat = await service.CreerEnseignantAsync(
            "Diallo", "Mamadou", "mamadou@ecampus.local", "Enseignant@2026!");

        Assert.True(resultat.Succes);

        using var verification = factory.NouveauContexte();
        var compte = await verification.Users.SingleAsync(u => u.Email == "mamadou@ecampus.local");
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

        await service.CreerEnseignantAsync("Diallo", "Mamadou", "duplique@ecampus.local", "Enseignant@2026!");
        var resultat = await service.CreerEnseignantAsync(
            "Autre", "Personne", "duplique@ecampus.local", "Enseignant@2026!");

        Assert.False(resultat.Succes);

        using var verification = factory.NouveauContexte();
        Assert.Equal(1, await verification.Users.CountAsync());
        Assert.Equal(1, await verification.Enseignants.CountAsync());
    }

    [Fact]
    public async Task CreerEnseignant_RoleAbsent_RefuseSansCreerDeCompte()
    {
        using var factory = new ServiceTestFactory();
        // On n'initialise PAS les rôles
        var service = CreerService(factory);

        var resultat = await service.CreerEnseignantAsync(
            "Diallo", "Mamadou", "mamadou@ecampus.local", "Enseignant@2026!");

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
            "Diallo", "Mamadou", "mamadou@ecampus.local", "abc");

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

        // On provoque un échec à la 3e écriture en supprimant la table cible
        await factory.Context.Database.ExecuteSqlRawAsync("DROP TABLE Enseignants;");

        await Assert.ThrowsAnyAsync<Exception>(() => service.CreerEnseignantAsync(
            "Diallo", "Mamadou", "mamadou@ecampus.local", "Enseignant@2026!"));

        // Le compte et le rôle créés aux étapes 1 et 2 doivent avoir été annulés
        using var verification = factory.NouveauContexte();
        Assert.Empty(await verification.Users.ToListAsync());
        Assert.Empty(await verification.UserRoles.ToListAsync());
    }

    // ---------- Responsable pédagogique ----------

    [Fact]
    public async Task CreerResponsable_Succes_CreeLeCompteEtLeRole()
    {
        using var factory = new ServiceTestFactory();
        await factory.InitialiserRolesAsync();
        var service = CreerService(factory);

        var resultat = await service.CreerResponsablePedagogiqueAsync(
            "Sow", "Aminata", "aminata@ecampus.local", "Responsable@2026!");

        Assert.True(resultat.Succes);

        using var verification = factory.NouveauContexte();
        var compte = await verification.Users.SingleAsync(u => u.Email == "aminata@ecampus.local");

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
            "Sow", "Aminata", "aminata@ecampus.local", "Responsable@2026!");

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
            "Sow", "Aminata", "duplique@ecampus.local", "Responsable@2026!");
        var resultat = await service.CreerResponsablePedagogiqueAsync(
            "Autre", "Personne", "duplique@ecampus.local", "Responsable@2026!");

        Assert.False(resultat.Succes);

        using var verification = factory.NouveauContexte();
        Assert.Equal(1, await verification.Users.CountAsync());
    }

    [Fact]
    public async Task CreerResponsable_RoleAbsent_RefuseSansCreerDeCompte()
    {
        using var factory = new ServiceTestFactory();
        // Rôles non initialisés
        var service = CreerService(factory);

        var resultat = await service.CreerResponsablePedagogiqueAsync(
            "Sow", "Aminata", "aminata@ecampus.local", "Responsable@2026!");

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
            "Sow", "Aminata", "aminata@ecampus.local", "abc");

        Assert.False(resultat.Succes);

        using var verification = factory.NouveauContexte();
        Assert.Empty(await verification.Users.ToListAsync());
    }
}