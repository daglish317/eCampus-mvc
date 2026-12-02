using eCampus.web.Models.ETextBook;
using eCampus.web.Services.ETextBook;
using eCampus.web.Tests.Infrastructure;

namespace eCampus.web.Tests.Services.ETextBook;

public class ConsultationCahierServiceTests
{
    private static EntreeCahierService CreerServiceEntree(ServiceTestFactory factory)
        => new(factory.Context, new CahierTexteService(factory.Context));

    private static DecisionCahierService CreerServiceDecision(ServiceTestFactory factory)
        => new(factory.Context, factory.UserManager);

    [Fact]
    public async Task ListerSeances_SansAucuneEntree_ToutesNonRemplies()
    {
        using var factory = new ServiceTestFactory();
        var programme = await factory.CreerProgrammeAsync();
        var enseignant = await factory.CreerEnseignantAsync();
        await factory.CreerAffectationAsync(enseignant.Id, programme.Id);
        await factory.CreerSeanceAsync(programme, enseignant, new DateTime(2026, 10, 5));
        await factory.CreerSeanceAsync(programme, enseignant, new DateTime(2026, 10, 12));

        var service = new ConsultationCahierService(factory.Context);
        var lignes = await service.ListerSeancesDuProgrammeAsync(programme.Id);

        Assert.Equal(2, lignes.Count);
        Assert.All(lignes, l => Assert.Equal(StatutCahier.NonRempli, l.Statut));
        Assert.All(lignes, l => Assert.Null(l.EntreeCahierId));
    }

    [Fact]
    public async Task ListerSeances_MelangeRempliesEtNonRemplies_StatutsCorrects()
    {
        using var factory = new ServiceTestFactory();
        var programme = await factory.CreerProgrammeAsync();
        var enseignant = await factory.CreerEnseignantAsync();
        await factory.CreerAffectationAsync(enseignant.Id, programme.Id);
        var premiere = await factory.CreerSeanceAsync(programme, enseignant, new DateTime(2026, 10, 5));
        await factory.CreerSeanceAsync(programme, enseignant, new DateTime(2026, 10, 12));

        var serviceEntree = CreerServiceEntree(factory);
        await serviceEntree.ObtenirOuCreerAsync(premiere.Id, enseignant.ApplicationUserId);

        var service = new ConsultationCahierService(factory.Context);
        var lignes = await service.ListerSeancesDuProgrammeAsync(programme.Id);

        Assert.Equal(2, lignes.Count);
        Assert.Equal(StatutCahier.EnPreparation, lignes[0].Statut);
        Assert.Equal(StatutCahier.NonRempli, lignes[1].Statut);
    }

    [Fact]
    public async Task ListerSeances_ProgrammeSansSeance_RetourneListeVide()
    {
        using var factory = new ServiceTestFactory();
        var programme = await factory.CreerProgrammeAsync();

        var service = new ConsultationCahierService(factory.Context);
        var lignes = await service.ListerSeancesDuProgrammeAsync(programme.Id);

        Assert.Empty(lignes);
    }

    [Fact]
    public async Task ListerEntreesEnAttente_RetourneSeulementLesSoumises()
    {
        using var factory = new ServiceTestFactory();
        var programme = await factory.CreerProgrammeAsync();
        var enseignant = await factory.CreerEnseignantAsync();
        await factory.CreerAffectationAsync(enseignant.Id, programme.Id);
        var soumise = await factory.CreerSeanceAsync(programme, enseignant, new DateTime(2026, 10, 5));
        var brouillon = await factory.CreerSeanceAsync(programme, enseignant, new DateTime(2026, 10, 12));

        var serviceEntree = CreerServiceEntree(factory);
        var entreeSoumise = await serviceEntree.ObtenirOuCreerAsync(soumise.Id, enseignant.ApplicationUserId);
        await serviceEntree.EnregistrerAsync(
            entreeSoumise.Valeur!.Id, enseignant.ApplicationUserId, "Contenu", null, null);
        await serviceEntree.SoumettreAsync(entreeSoumise.Valeur.Id, enseignant.ApplicationUserId);

        // La seconde reste en préparation
        await serviceEntree.ObtenirOuCreerAsync(brouillon.Id, enseignant.ApplicationUserId);

        var service = new ConsultationCahierService(factory.Context);
        var file = await service.ListerEntreesEnAttenteAsync();

        Assert.Single(file);
        Assert.Equal(entreeSoumise.Valeur.Id, file[0].EntreeCahierId);
        Assert.Equal("Algorithmique", file[0].Matiere);
        Assert.Equal("Mamadou Diallo", file[0].EnseignantComplet);
    }

    [Fact]
    public async Task ObtenirDetail_AvecDecisions_RetourneToutLHistorique()
    {
        using var factory = new ServiceTestFactory();
        var programme = await factory.CreerProgrammeAsync();
        var enseignant = await factory.CreerEnseignantAsync();
        await factory.CreerAffectationAsync(enseignant.Id, programme.Id);
        var seance = await factory.CreerSeanceAsync(programme, enseignant);
        var responsable = await factory.CreerResponsablePedagogiqueAsync();

        var serviceEntree = CreerServiceEntree(factory);
        var serviceDecision = CreerServiceDecision(factory);
        var entree = await serviceEntree.ObtenirOuCreerAsync(seance.Id, enseignant.ApplicationUserId);
        var entreeId = entree.Valeur!.Id;

        await serviceEntree.EnregistrerAsync(entreeId, enseignant.ApplicationUserId, "Version 1", null, null);
        await serviceEntree.SoumettreAsync(entreeId, enseignant.ApplicationUserId);
        await serviceDecision.RetournerAsync(entreeId, responsable.Id, "Trop vague.");
        await serviceEntree.EnregistrerAsync(entreeId, enseignant.ApplicationUserId, "Version 2", null, null);
        await serviceEntree.SoumettreAsync(entreeId, enseignant.ApplicationUserId);
        await serviceDecision.ValiderAsync(entreeId, responsable.Id);

        var service = new ConsultationCahierService(factory.Context);
        var detail = await service.ObtenirDetailAsync(entreeId);

        Assert.NotNull(detail);
        Assert.Equal(StatutCahier.Valide, detail!.Statut);
        Assert.Equal("Version 2", detail.ContenuEnseigne);
        Assert.Equal(2, detail.Decisions.Count);
        Assert.Equal("Trop vague.", detail.Decisions[0].Commentaire);
        Assert.Equal("Aminata Sow", detail.Decisions[0].AuteurComplet);
    }

    [Fact]
    public async Task ObtenirDetail_EntreeInexistante_RetourneNull()
    {
        using var factory = new ServiceTestFactory();
        var service = new ConsultationCahierService(factory.Context);

        var detail = await service.ObtenirDetailAsync(9999);

        Assert.Null(detail);
    }

    [Fact]
    public async Task CalculerSuivi_UneSeanceValideeSurDeux_CompteLesHeuresRealisees()
    {
        using var factory = new ServiceTestFactory();
        var programme = await factory.CreerProgrammeAsync();
        var enseignant = await factory.CreerEnseignantAsync();
        await factory.CreerAffectationAsync(enseignant.Id, programme.Id);
        var validee = await factory.CreerSeanceAsync(programme, enseignant, new DateTime(2026, 10, 5));
        await factory.CreerSeanceAsync(programme, enseignant, new DateTime(2026, 10, 12));
        var responsable = await factory.CreerResponsablePedagogiqueAsync();

        var serviceEntree = CreerServiceEntree(factory);
        var entree = await serviceEntree.ObtenirOuCreerAsync(validee.Id, enseignant.ApplicationUserId);
        await serviceEntree.EnregistrerAsync(
            entree.Valeur!.Id, enseignant.ApplicationUserId, "Contenu", null, null);
        await serviceEntree.SoumettreAsync(entree.Valeur.Id, enseignant.ApplicationUserId);
        await CreerServiceDecision(factory).ValiderAsync(entree.Valeur.Id, responsable.Id);

        var service = new ConsultationCahierService(factory.Context);
        var suivi = await service.CalculerSuiviAsync(programme.Id);

        Assert.Equal(2, suivi.NombreSeances);
        Assert.Equal(1, suivi.NombreValidees);
        Assert.Equal(1, suivi.NombreNonRemplies);
        Assert.Equal(TimeSpan.FromHours(4), suivi.HeuresPrevues);
        Assert.Equal(TimeSpan.FromHours(2), suivi.HeuresRealisees);
    }

    [Fact]
    public async Task CalculerSuivi_AucuneSeanceValidee_ZeroHeureRealisee()
    {
        using var factory = new ServiceTestFactory();
        var programme = await factory.CreerProgrammeAsync();
        var enseignant = await factory.CreerEnseignantAsync();
        await factory.CreerAffectationAsync(enseignant.Id, programme.Id);
        await factory.CreerSeanceAsync(programme, enseignant);

        var service = new ConsultationCahierService(factory.Context);
        var suivi = await service.CalculerSuiviAsync(programme.Id);

        Assert.Equal(1, suivi.NombreSeances);
        Assert.Equal(0, suivi.NombreValidees);
        Assert.Equal(1, suivi.NombreNonRemplies);
        Assert.Equal(TimeSpan.FromHours(2), suivi.HeuresPrevues);
        Assert.Equal(TimeSpan.Zero, suivi.HeuresRealisees);
    }
}