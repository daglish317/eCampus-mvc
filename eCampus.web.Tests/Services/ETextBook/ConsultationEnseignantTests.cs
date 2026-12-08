using eCampus.web.Models.ETextBook;
using eCampus.web.Services.ETextBook;
using eCampus.web.Tests.Infrastructure;

namespace eCampus.web.Tests.Services.ETextBook;

public class ConsultationEnseignantTests
{
    [Fact]
    public async Task ListerSeancesEnseignant_RetourneSesSeancesAvecStatut()
    {
        using var factory = new ServiceTestFactory();
        var programme = await factory.CreerProgrammeAsync();
        var enseignant = await factory.CreerEnseignantAsync();
        await factory.CreerAffectationAsync(enseignant.Id, programme.Id);
        var premiere = await factory.CreerSeanceAsync(programme, enseignant, new DateTime(2026, 10, 5));
        await factory.CreerSeanceAsync(programme, enseignant, new DateTime(2026, 10, 12));

        var serviceEntree = new EntreeCahierService(factory.Context, new CahierTexteService(factory.Context));
        await serviceEntree.ObtenirOuCreerAsync(premiere.Id, enseignant.ApplicationUserId);

        var service = new ConsultationCahierService(factory.Context);
        var lignes = await service.ListerSeancesEnseignantAsync(enseignant.ApplicationUserId);

        Assert.Equal(2, lignes.Count);
        Assert.Equal(StatutCahier.EnPreparation, lignes[0].Statut);
        Assert.Equal(StatutCahier.NonRempli, lignes[1].Statut);
        Assert.Equal("Algorithmique", lignes[0].Matiere);
    }

    [Fact]
    public async Task ListerSeancesEnseignant_NeRetournePasLesSeancesDUnAutre()
    {
        using var factory = new ServiceTestFactory();
        var programme = await factory.CreerProgrammeAsync();
        var titulaire = await factory.CreerEnseignantAsync();
        var autre = await factory.CreerEnseignantAsync("autre@ecampus.local", "Autre", "Prof");
        await factory.CreerAffectationAsync(titulaire.Id, programme.Id);
        await factory.CreerSeanceAsync(programme, titulaire);

        var service = new ConsultationCahierService(factory.Context);
        var lignes = await service.ListerSeancesEnseignantAsync(autre.ApplicationUserId);

        Assert.Empty(lignes);
    }
}