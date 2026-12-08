using eCampus.web.Models.ETextBook;
using eCampus.web.Services.ETextBook;
using eCampus.web.Tests.Infrastructure;

namespace eCampus.web.Tests.Services.ETextBook;

public class PublicationTests
{
    private static EntreeCahierService CreerService(ServiceTestFactory factory)
        => new(factory.Context, new CahierTexteService(factory.Context));

    [Fact]
    public async Task ObtenirOuCreer_SeanceNonPubliee_Refusee()
    {
        using var factory = new ServiceTestFactory();
        var programme = await factory.CreerProgrammeAsync();
        var enseignant = await factory.CreerEnseignantAsync();
        await factory.CreerAffectationAsync(enseignant.Id, programme.Id);
        var seance = await factory.CreerSeanceAsync(programme, enseignant, estPubliee: false);

        var service = CreerService(factory);
        var resultat = await service.ObtenirOuCreerAsync(seance.Id, enseignant.ApplicationUserId);

        Assert.False(resultat.Succes);
        Assert.Contains("publiée", resultat.MessageErreur);
    }

    [Fact]
    public async Task ObtenirOuCreer_ProgrammeHebdoNonPublie_Refusee()
    {
        using var factory = new ServiceTestFactory();
        var programme = await factory.CreerProgrammeAsync();
        var enseignant = await factory.CreerEnseignantAsync();
        await factory.CreerAffectationAsync(enseignant.Id, programme.Id);
        var seance = await factory.CreerSeanceAsync(programme, enseignant, estPubliee: true, hebdoPublie: false);

        var service = CreerService(factory);
        var resultat = await service.ObtenirOuCreerAsync(seance.Id, enseignant.ApplicationUserId);

        Assert.False(resultat.Succes);
        Assert.Contains("hebdomadaire", resultat.MessageErreur);
    }

    [Fact]
    public async Task ObtenirOuCreer_ToutPublie_CreeLEntree()
    {
        using var factory = new ServiceTestFactory();
        var programme = await factory.CreerProgrammeAsync();
        var enseignant = await factory.CreerEnseignantAsync();
        await factory.CreerAffectationAsync(enseignant.Id, programme.Id);
        var seance = await factory.CreerSeanceAsync(programme, enseignant);

        var service = CreerService(factory);
        var resultat = await service.ObtenirOuCreerAsync(seance.Id, enseignant.ApplicationUserId);

        Assert.True(resultat.Succes);
    }

    [Fact]
    public async Task ListerSeancesEnseignant_NAffichePasLesSeancesNonPubliees()
    {
        using var factory = new ServiceTestFactory();
        var programme = await factory.CreerProgrammeAsync();
        var enseignant = await factory.CreerEnseignantAsync();
        await factory.CreerAffectationAsync(enseignant.Id, programme.Id);
        await factory.CreerSeanceAsync(programme, enseignant, new DateTime(2026, 10, 5), estPubliee: true);
        await factory.CreerSeanceAsync(programme, enseignant, new DateTime(2026, 10, 12), estPubliee: false);

        var service = new ConsultationCahierService(factory.Context);
        var lignes = await service.ListerSeancesEnseignantAsync(enseignant.ApplicationUserId);

        Assert.Single(lignes);
        Assert.Equal(new DateTime(2026, 10, 5), lignes[0].Date);
    }
}