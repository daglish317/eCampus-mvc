using eCampus.web.Models.ETextBook;
using eCampus.web.Services.ETextBook;
using eCampus.web.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace eCampus.web.Tests.Services.ETextBook;

public class DecisionCahierServiceTests
{
    private static DecisionCahierService CreerService(ServiceTestFactory factory)
        => new(factory.Context, factory.UserManager);

    private static EntreeCahierService CreerServiceEntree(ServiceTestFactory factory)
        => new(factory.Context, new CahierTexteService(factory.Context));

    // Prépare une entrée déjà soumise, prête à être validée ou retournée
    private static async Task<(int entreeId, string responsableId)> PreparerEntreeSoumiseAsync(
        ServiceTestFactory factory)
    {
        var programme = await factory.CreerProgrammeAsync();
        var enseignant = await factory.CreerEnseignantAsync();
        await factory.CreerAffectationAsync(enseignant.Id, programme.Id);
        var seance = await factory.CreerSeanceAsync(programme, enseignant);
        var responsable = await factory.CreerResponsablePedagogiqueAsync();

        var serviceEntree = CreerServiceEntree(factory);
        var entree = await serviceEntree.ObtenirOuCreerAsync(seance.Id, enseignant.ApplicationUserId);
        await serviceEntree.EnregistrerAsync(
            entree.Valeur!.Id, enseignant.ApplicationUserId, "Les graphes", null, null);
        await serviceEntree.SoumettreAsync(entree.Valeur.Id, enseignant.ApplicationUserId);

        return (entree.Valeur.Id, responsable.Id);
    }

    [Fact]
    public async Task Valider_EntreeSoumise_PasseValideEtEnregistreLaDecision()
    {
        using var factory = new ServiceTestFactory();
        var (entreeId, responsableId) = await PreparerEntreeSoumiseAsync(factory);
        var service = CreerService(factory);

        var resultat = await service.ValiderAsync(entreeId, responsableId);

        Assert.True(resultat.Succes);

        using var verification = factory.NouveauContexte();
        var entree = await verification.EntreesCahier.FirstAsync(e => e.Id == entreeId);
        Assert.Equal(StatutCahier.Valide, entree.Statut);

        var decision = await verification.DecisionsCahier.SingleAsync(d => d.EntreeCahierId == entreeId);
        Assert.Equal(TypeDecisionCahier.Validation, decision.Decision);
    }

    [Fact]
    public async Task Valider_EnregistreLAuteurEtLaDate()
    {
        using var factory = new ServiceTestFactory();
        var (entreeId, responsableId) = await PreparerEntreeSoumiseAsync(factory);
        var service = CreerService(factory);

        await service.ValiderAsync(entreeId, responsableId);

        using var verification = factory.NouveauContexte();
        var decision = await verification.DecisionsCahier.SingleAsync(d => d.EntreeCahierId == entreeId);
        Assert.Equal(responsableId, decision.ApplicationUserId);
        Assert.True(decision.DateDecision <= DateTime.UtcNow);
        Assert.True(decision.DateDecision > DateTime.UtcNow.AddMinutes(-5));
    }

    [Fact]
    public async Task Valider_EntreeDejaValidee_Refuse()
    {
        using var factory = new ServiceTestFactory();
        var (entreeId, responsableId) = await PreparerEntreeSoumiseAsync(factory);
        var service = CreerService(factory);
        await service.ValiderAsync(entreeId, responsableId);

        var resultat = await service.ValiderAsync(entreeId, responsableId);

        Assert.False(resultat.Succes);

        using var verification = factory.NouveauContexte();
        Assert.Equal(1, await verification.DecisionsCahier.CountAsync());
    }

    [Fact]
    public async Task Valider_UtilisateurSansRoleResponsable_Refuse()
    {
        using var factory = new ServiceTestFactory();
        var (entreeId, _) = await PreparerEntreeSoumiseAsync(factory);
        var autreCompte = await factory.CreerEnseignantAsync("autre@ecampus.local", "Autre", "Prof");
        var service = CreerService(factory);

        var resultat = await service.ValiderAsync(entreeId, autreCompte.ApplicationUserId);

        Assert.False(resultat.Succes);

        using var verification = factory.NouveauContexte();
        Assert.Empty(await verification.DecisionsCahier.ToListAsync());
    }

    [Fact]
    public async Task Retourner_SansCommentaire_Refuse()
    {
        using var factory = new ServiceTestFactory();
        var (entreeId, responsableId) = await PreparerEntreeSoumiseAsync(factory);
        var service = CreerService(factory);

        var resultat = await service.RetournerAsync(entreeId, responsableId, "");

        Assert.False(resultat.Succes);

        using var verification = factory.NouveauContexte();
        var entree = await verification.EntreesCahier.FirstAsync(e => e.Id == entreeId);
        Assert.Equal(StatutCahier.EnAttente, entree.Statut);
        Assert.Empty(await verification.DecisionsCahier.ToListAsync());
    }

    [Fact]
    public async Task Retourner_CommentaireDEspaces_Refuse()
    {
        using var factory = new ServiceTestFactory();
        var (entreeId, responsableId) = await PreparerEntreeSoumiseAsync(factory);
        var service = CreerService(factory);

        var resultat = await service.RetournerAsync(entreeId, responsableId, "   ");

        Assert.False(resultat.Succes);
    }

    [Fact]
    public async Task Retourner_AvecCommentaire_PasseRetourne()
    {
        using var factory = new ServiceTestFactory();
        var (entreeId, responsableId) = await PreparerEntreeSoumiseAsync(factory);
        var service = CreerService(factory);

        var resultat = await service.RetournerAsync(
            entreeId, responsableId, "Précisez les exercices réalisés.");

        Assert.True(resultat.Succes);

        using var verification = factory.NouveauContexte();
        var entree = await verification.EntreesCahier.FirstAsync(e => e.Id == entreeId);
        Assert.Equal(StatutCahier.Retourne, entree.Statut);

        var decision = await verification.DecisionsCahier.SingleAsync(d => d.EntreeCahierId == entreeId);
        Assert.Equal(TypeDecisionCahier.RetourCorrection, decision.Decision);
        Assert.Equal("Précisez les exercices réalisés.", decision.Commentaire);
    }

    [Fact]
    public async Task RetourPuisCorrectionPuisValidation_GardeToutLHistorique()
    {
        using var factory = new ServiceTestFactory();
        var programme = await factory.CreerProgrammeAsync();
        var enseignant = await factory.CreerEnseignantAsync();
        await factory.CreerAffectationAsync(enseignant.Id, programme.Id);
        var seance = await factory.CreerSeanceAsync(programme, enseignant);
        var responsable = await factory.CreerResponsablePedagogiqueAsync();

        var serviceEntree = CreerServiceEntree(factory);
        var service = CreerService(factory);

        var entree = await serviceEntree.ObtenirOuCreerAsync(seance.Id, enseignant.ApplicationUserId);
        var entreeId = entree.Valeur!.Id;

        await serviceEntree.EnregistrerAsync(entreeId, enseignant.ApplicationUserId, "Version 1", null, null);
        await serviceEntree.SoumettreAsync(entreeId, enseignant.ApplicationUserId);
        await service.RetournerAsync(entreeId, responsable.Id, "Contenu trop vague.");

        // RG10.6 : l'enseignant corrige puis resoumet
        var correction = await serviceEntree.EnregistrerAsync(
            entreeId, enseignant.ApplicationUserId, "Version 2 détaillée", null, null);
        Assert.True(correction.Succes);
        await serviceEntree.SoumettreAsync(entreeId, enseignant.ApplicationUserId);

        await service.ValiderAsync(entreeId, responsable.Id);

        using var verification = factory.NouveauContexte();
        var entreeFinale = await verification.EntreesCahier.FirstAsync(e => e.Id == entreeId);
        Assert.Equal(StatutCahier.Valide, entreeFinale.Statut);
        Assert.Equal("Version 2 détaillée", entreeFinale.ContenuEnseigne);

        // RG10.7 : les deux décisions sont conservées
        var decisions = await verification.DecisionsCahier
            .Where(d => d.EntreeCahierId == entreeId)
            .OrderBy(d => d.DateDecision)
            .ToListAsync();

        Assert.Equal(2, decisions.Count);
        Assert.Equal(TypeDecisionCahier.RetourCorrection, decisions[0].Decision);
        Assert.Equal(TypeDecisionCahier.Validation, decisions[1].Decision);
    }

    [Fact]
    public async Task Valider_EntreeNonSoumise_Refuse()
    {
        using var factory = new ServiceTestFactory();
        var programme = await factory.CreerProgrammeAsync();
        var enseignant = await factory.CreerEnseignantAsync();
        await factory.CreerAffectationAsync(enseignant.Id, programme.Id);
        var seance = await factory.CreerSeanceAsync(programme, enseignant);
        var responsable = await factory.CreerResponsablePedagogiqueAsync();

        var serviceEntree = CreerServiceEntree(factory);
        var entree = await serviceEntree.ObtenirOuCreerAsync(seance.Id, enseignant.ApplicationUserId);
        // L'entrée reste en préparation : pas de soumission

        var service = CreerService(factory);
        var resultat = await service.ValiderAsync(entree.Valeur!.Id, responsable.Id);

        Assert.False(resultat.Succes);
    }

    [Fact]
    public async Task Valider_EntreeInexistante_Refuse()
    {
        using var factory = new ServiceTestFactory();
        var responsable = await factory.CreerResponsablePedagogiqueAsync();
        var service = CreerService(factory);

        var resultat = await service.ValiderAsync(9999, responsable.Id);

        Assert.False(resultat.Succes);
    }
}