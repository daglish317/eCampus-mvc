using eCampus.web.Models.ETextBook;
using eCampus.web.Services.ETextBook;
using eCampus.web.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace eCampus.web.Tests.Services.ETextBook;

public class CahierTexteServiceTests
{
    [Fact]
    public async Task ObtenirOuCreer_ProgrammeSansCahier_CreeLeCahier()
    {
        using var factory = new ServiceTestFactory();
        var programme = await factory.CreerProgrammeAsync();
        var service = new CahierTexteService(factory.Context);

        var resultat = await service.ObtenirOuCreerAsync(programme.Id);

        Assert.True(resultat.Succes);
        Assert.NotNull(resultat.Valeur);
        Assert.Equal(programme.Id, resultat.Valeur!.ProgrammeId);

        using var verification = factory.NouveauContexte();
        Assert.Equal(1, await verification.CahiersTexte.CountAsync());
    }

    [Fact]
    public async Task ObtenirOuCreer_DeuxAppels_RetourneLeMemeCahier()
    {
        using var factory = new ServiceTestFactory();
        var programme = await factory.CreerProgrammeAsync();
        var service = new CahierTexteService(factory.Context);

        var premier = await service.ObtenirOuCreerAsync(programme.Id);
        var second = await service.ObtenirOuCreerAsync(programme.Id);

        Assert.True(premier.Succes);
        Assert.True(second.Succes);
        Assert.Equal(premier.Valeur!.Id, second.Valeur!.Id);

        using var verification = factory.NouveauContexte();
        Assert.Equal(1, await verification.CahiersTexte.CountAsync());
    }

    [Fact]
    public async Task ObtenirOuCreer_ProgrammeInexistant_EchecSansRienCreer()
    {
        using var factory = new ServiceTestFactory();
        var service = new CahierTexteService(factory.Context);

        var resultat = await service.ObtenirOuCreerAsync(9999);

        Assert.False(resultat.Succes);
        Assert.Null(resultat.Valeur);

        using var verification = factory.NouveauContexte();
        Assert.Empty(await verification.CahiersTexte.ToListAsync());
    }

    [Fact]
    public async Task ObtenirOuCreer_DeuxProgrammes_CreeDeuxCahiersDistincts()
    {
        using var factory = new ServiceTestFactory();
        var premierProgramme = await factory.CreerProgrammeAsync();
        var secondProgramme = await factory.CreerProgrammeAsync("Base de données", "BDD201");
        var service = new CahierTexteService(factory.Context);

        var premier = await service.ObtenirOuCreerAsync(premierProgramme.Id);
        var second = await service.ObtenirOuCreerAsync(secondProgramme.Id);

        Assert.NotEqual(premier.Valeur!.Id, second.Valeur!.Id);

        using var verification = factory.NouveauContexte();
        Assert.Equal(2, await verification.CahiersTexte.CountAsync());
    }

    [Fact]
    public async Task ObtenirParProgramme_CahierAbsent_RetourneNullSansCreer()
    {
        using var factory = new ServiceTestFactory();
        var programme = await factory.CreerProgrammeAsync();
        var service = new CahierTexteService(factory.Context);

        var cahier = await service.ObtenirParProgrammeAsync(programme.Id);

        Assert.Null(cahier);

        using var verification = factory.NouveauContexte();
        Assert.Empty(await verification.CahiersTexte.ToListAsync());
    }

    [Fact]
    public async Task DeuxCahiersPourUnMemeProgramme_SontRefusesParLaBase()
    {
        using var factory = new ServiceTestFactory();
        var programme = await factory.CreerProgrammeAsync();
        var service = new CahierTexteService(factory.Context);
        await service.ObtenirOuCreerAsync(programme.Id);

        // On tente de forcer un doublon en contournant le service : la base doit refuser (RG07.2)
        factory.Context.CahiersTexte.Add(new CahierTexte { ProgrammeId = programme.Id });

        await Assert.ThrowsAsync<DbUpdateException>(() => factory.Context.SaveChangesAsync());
    }
}