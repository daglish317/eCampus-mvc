using eCampus.web.Models.ETextBook;
using eCampus.web.Services.ETextBook;
using eCampus.web.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace eCampus.web.Tests.Services.ETextBook;

public class RepriseEtDisponibiliteTests
{
    private static EntreeCahierService CreerService(ServiceTestFactory factory)
        => new(factory.Context, new CahierTexteService(factory.Context));

    private static DecisionCahierService CreerDecision(ServiceTestFactory factory)
        => new(factory.Context, factory.UserManager);

    // Séance passée, affectation large : robuste quelle que soit la date d'exécution
    private static async Task<(Models.EAcademie.Programme programme, Models.EAcademie.Enseignant enseignant, Models.EAcademie.Seance seance)>
        PreparerAsync(ServiceTestFactory factory)
    {
        var programme = await factory.CreerProgrammeAsync();
        var enseignant = await factory.CreerEnseignantAsync();
        await factory.CreerAffectationAsync(enseignant.Id, programme.Id, DateTime.Today.AddDays(-60));
        var seance = await factory.CreerSeanceAsync(programme, enseignant, DateTime.Today.AddDays(-7));
        return (programme, enseignant, seance);
    }

    private static async Task ReactiverProgrammeAsync(ServiceTestFactory factory, int programmeId, bool actif)
    {
        var programme = await factory.Context.Programmes.FirstAsync(p => p.Id == programmeId);
        programme.EstActif = actif;
        await factory.Context.SaveChangesAsync();
    }

    private static async Task ReaffecterSeanceAsync(ServiceTestFactory factory, int seanceId, int enseignantId)
    {
        var seance = await factory.Context.Seances.FirstAsync(s => s.Id == seanceId);
        seance.EnseignantId = enseignantId;
        await factory.Context.SaveChangesAsync();
    }

    [Fact]
    public async Task ObtenirOuCreer_SeanceFuture_Refusee()
    {
        using var factory = new ServiceTestFactory();
        var programme = await factory.CreerProgrammeAsync();
        var enseignant = await factory.CreerEnseignantAsync();
        await factory.CreerAffectationAsync(enseignant.Id, programme.Id, DateTime.Today.AddDays(-60));
        var seance = await factory.CreerSeanceAsync(programme, enseignant, DateTime.Today.AddDays(7));

        var resultat = await CreerService(factory).ObtenirOuCreerAsync(seance.Id, enseignant.ApplicationUserId);

        Assert.False(resultat.Succes);
        Assert.Contains("à venir", resultat.MessageErreur);
    }

    [Fact]
    public async Task ObtenirOuCreer_SeanceAujourdhui_Autorisee()
    {
        using var factory = new ServiceTestFactory();
        var programme = await factory.CreerProgrammeAsync();
        var enseignant = await factory.CreerEnseignantAsync();
        await factory.CreerAffectationAsync(enseignant.Id, programme.Id, DateTime.Today.AddDays(-60));
        var seance = await factory.CreerSeanceAsync(programme, enseignant, DateTime.Today);

        var resultat = await CreerService(factory).ObtenirOuCreerAsync(seance.Id, enseignant.ApplicationUserId);

        Assert.True(resultat.Succes);
    }

    [Fact]
    public async Task ObtenirOuCreer_ProgrammeInactif_Refusee()
    {
        using var factory = new ServiceTestFactory();
        var (programme, enseignant, seance) = await PreparerAsync(factory);
        await ReactiverProgrammeAsync(factory, programme.Id, false);

        var resultat = await CreerService(factory).ObtenirOuCreerAsync(seance.Id, enseignant.ApplicationUserId);

        Assert.False(resultat.Succes);
        Assert.Contains("plus actif", resultat.MessageErreur);
    }

    [Fact]
    public async Task Reprise_NouveauTitulaire_PeutModifierLeBrouillon()
    {
        using var factory = new ServiceTestFactory();
        var (programme, ancien, seance) = await PreparerAsync(factory);
        var service = CreerService(factory);

        var ouverture = await service.ObtenirOuCreerAsync(seance.Id, ancien.ApplicationUserId);
        var entreeId = ouverture.Valeur!.Id;
        await service.EnregistrerAsync(entreeId, ancien.ApplicationUserId, "Version de l'ancien", null, null);

        var nouveau = await factory.CreerEnseignantAsync("nouveau@ecampus.local", "Autre", "Prof");
        await factory.CreerAffectationAsync(nouveau.Id, programme.Id, DateTime.Today.AddDays(-60));
        await ReaffecterSeanceAsync(factory, seance.Id, nouveau.Id);

        var reprise = await service.ObtenirOuCreerAsync(seance.Id, nouveau.ApplicationUserId);
        Assert.True(reprise.Succes);
        Assert.Equal(nouveau.Id, reprise.Valeur!.EnseignantId);

        var modification = await service.EnregistrerAsync(
            entreeId, nouveau.ApplicationUserId, "Version du nouveau", null, null);
        Assert.True(modification.Succes);

        using var verification = factory.NouveauContexte();
        var relue = await verification.EntreesCahier.FirstAsync(e => e.Id == entreeId);
        Assert.Equal("Version du nouveau", relue.ContenuEnseigne);
        Assert.Equal(nouveau.Id, relue.EnseignantId);
    }

    [Fact]
    public async Task Reprise_AncienEnseignant_NePeutPlusModifier()
    {
        using var factory = new ServiceTestFactory();
        var (programme, ancien, seance) = await PreparerAsync(factory);
        var service = CreerService(factory);

        var ouverture = await service.ObtenirOuCreerAsync(seance.Id, ancien.ApplicationUserId);
        var entreeId = ouverture.Valeur!.Id;

        var nouveau = await factory.CreerEnseignantAsync("nouveau@ecampus.local", "Autre", "Prof");
        await factory.CreerAffectationAsync(nouveau.Id, programme.Id, DateTime.Today.AddDays(-60));
        await ReaffecterSeanceAsync(factory, seance.Id, nouveau.Id);
        await service.ObtenirOuCreerAsync(seance.Id, nouveau.ApplicationUserId);

        var tentative = await service.EnregistrerAsync(
            entreeId, ancien.ApplicationUserId, "L'ancien écrit encore", null, null);

        Assert.False(tentative.Succes);
    }

    [Fact]
    public async Task Reprise_EntreeValidee_GardeLAuteurDOrigine()
    {
        using var factory = new ServiceTestFactory();
        var (programme, ancien, seance) = await PreparerAsync(factory);
        var service = CreerService(factory);
        var responsable = await factory.CreerResponsablePedagogiqueAsync();

        var ouverture = await service.ObtenirOuCreerAsync(seance.Id, ancien.ApplicationUserId);
        var entreeId = ouverture.Valeur!.Id;
        await service.EnregistrerAsync(entreeId, ancien.ApplicationUserId, "Contenu validé", null, null);
        await service.SoumettreAsync(entreeId, ancien.ApplicationUserId);
        await CreerDecision(factory).ValiderAsync(entreeId, responsable.Id);

        var nouveau = await factory.CreerEnseignantAsync("nouveau@ecampus.local", "Autre", "Prof");
        await factory.CreerAffectationAsync(nouveau.Id, programme.Id, DateTime.Today.AddDays(-60));
        await ReaffecterSeanceAsync(factory, seance.Id, nouveau.Id);
        await service.ObtenirOuCreerAsync(seance.Id, nouveau.ApplicationUserId);

        using var verification = factory.NouveauContexte();
        var relue = await verification.EntreesCahier.FirstAsync(e => e.Id == entreeId);
        Assert.Equal(ancien.Id, relue.EnseignantId);
        Assert.Equal(StatutCahier.Valide, relue.Statut);

        var tentative = await service.EnregistrerAsync(
            entreeId, nouveau.ApplicationUserId, "Réécriture interdite", null, null);
        Assert.False(tentative.Succes);
    }
}