using eCampus.web.Common;
using eCampus.web.Services.Admin;
using eCampus.web.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace eCampus.web.Tests.Services.Admin;

public class CompteEtudiantTests
{
    private static CompteService CreerService(ServiceTestFactory factory)
        => new(factory.Context, factory.UserManager, factory.RoleManager, new NotificationCompteSpy());

    [Fact]
    public async Task CreerEtudiant_Succes_CreeLeCompteLeRoleEtLEntite()
    {
        using var factory = new ServiceTestFactory();
        await factory.InitialiserRolesAsync();
        var service = CreerService(factory);

        var resultat = await service.CreerEtudiantAsync(
            "Ba", "Fatou", "fatou@saintjeaningenieur.org", "Etudiant@2026!", "ETU-2026-001");

        Assert.True(resultat.Succes);

        using var verification = factory.NouveauContexte();
        var etudiant = await verification.Etudiants.SingleAsync(e => e.Matricule == "ETU-2026-001");
        Assert.Equal("Ba", etudiant.Nom);
        Assert.Equal(resultat.Valeur, etudiant.ApplicationUserId);

        var compte = await factory.UserManager.FindByIdAsync(resultat.Valeur!);
        var roles = await factory.UserManager.GetRolesAsync(compte!);
        Assert.Contains(Roles.Etudiant, roles);
        Assert.True(compte!.DoitChangerMotDePasse);
    }

    [Fact]
    public async Task CreerEtudiant_MatriculeDejaUtilise_RefuseSansRienCreer()
    {
        using var factory = new ServiceTestFactory();
        await factory.InitialiserRolesAsync();
        var service = CreerService(factory);

        await service.CreerEtudiantAsync(
            "Ba", "Fatou", "fatou@saintjeaningenieur.org", "Etudiant@2026!", "ETU-2026-001");

        var resultat = await service.CreerEtudiantAsync(
            "Autre", "Personne", "autre@saintjeaningenieur.org", "Etudiant@2026!", "ETU-2026-001");

        Assert.False(resultat.Succes);
        Assert.Contains("matricule", resultat.MessageErreur, StringComparison.OrdinalIgnoreCase);

        using var verification = factory.NouveauContexte();
        Assert.Equal(1, await verification.Users.CountAsync());
        Assert.Equal(1, await verification.Etudiants.CountAsync());
    }

    [Fact]
    public async Task CreerEtudiant_MatriculeVide_Refuse()
    {
        using var factory = new ServiceTestFactory();
        await factory.InitialiserRolesAsync();
        var service = CreerService(factory);

        var resultat = await service.CreerEtudiantAsync(
            "Ba", "Fatou", "fatou@saintjeaningenieur.org", "Etudiant@2026!", "   ");

        Assert.False(resultat.Succes);

        using var verification = factory.NouveauContexte();
        Assert.Empty(await verification.Users.ToListAsync());
    }

    [Fact]
    public async Task CreerEtudiant_EmailHorsDomaine_Refuse()
    {
        using var factory = new ServiceTestFactory();
        await factory.InitialiserRolesAsync();
        var service = CreerService(factory);

        var resultat = await service.CreerEtudiantAsync(
            "Ba", "Fatou", "fatou@gmail.com", "Etudiant@2026!", "ETU-2026-001");

        Assert.False(resultat.Succes);

        using var verification = factory.NouveauContexte();
        Assert.Empty(await verification.Etudiants.ToListAsync());
    }

    [Fact]
    public async Task CreerEtudiant_EchecCreationEtudiant_AnnuleAussiLeCompte()
    {
        using var factory = new ServiceTestFactory();
        await factory.InitialiserRolesAsync();
        var service = CreerService(factory);

        await factory.Context.Database.ExecuteSqlRawAsync("DROP TABLE Etudiants;");

        await Assert.ThrowsAnyAsync<Exception>(() => service.CreerEtudiantAsync(
            "Ba", "Fatou", "fatou@saintjeaningenieur.org", "Etudiant@2026!", "ETU-2026-001"));

        using var verification = factory.NouveauContexte();
        Assert.Empty(await verification.Users.ToListAsync());
        Assert.Empty(await verification.UserRoles.ToListAsync());
    }
}