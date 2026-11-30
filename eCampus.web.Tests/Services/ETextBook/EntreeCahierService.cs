using eCampus.web.Models.EAcademie;
using eCampus.web.Models.ETextBook;
using eCampus.web.Services.ETextBook;
using eCampus.web.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace eCampus.web.Tests.Services.ETextBook;

public class EntreeCahierServiceTests
{
    private static EntreeCahierService CreerService(ServiceTestFactory factory)
        => new(factory.Context, new CahierTexteService(factory.Context));

    private static async Task<(Programme programme, Enseignant enseignant, Seance seance)> PreparerSeanceAsync(
        ServiceTestFactory factory)
    {
        var programme = await factory.CreerProgrammeAsync();
        var enseignant = await factory.CreerEnseignantAsync();
        await factory.CreerAffectationAsync(enseignant.Id, programme.Id);
        var seance = await factory.CreerSeanceAsync(programme, enseignant);

        return (programme, enseignant, seance);
    }

    private static async Task DefinirStatutAsync(ServiceTestFactory factory, int entreeId, StatutCahier statut)
    {
        var entree = await factory.Context.EntreesCahier.FirstAsync(e => e.Id == entreeId);
        entree.Statut = statut;
        await factory.Context.SaveChangesAsync();
    }

    [Fact]
    public async Task ObtenirOuCreer_SeanceValide_CreeUneEntreeEnPreparation()
    {
        using var factory = new ServiceTestFactory();
        var (_, enseignant, seance) = await PreparerSeanceAsync(factory);
        var service = CreerService(factory);

        var resultat = await service.ObtenirOuCreerAsync(seance.Id, enseignant.ApplicationUserId);

        Assert.True(resultat.Succes);
        Assert.Equal(StatutCahier.EnPreparation, resultat.Valeur!.Statut);
        Assert.Equal(seance.Id, resultat.Valeur.SeanceId);

        using var verification = factory.NouveauContexte();
        Assert.Equal(1, await verification.EntreesCahier.CountAsync());
        Assert.Equal(1, await verification.CahiersTexte.CountAsync());
    }

    [Fact]
    public async Task ObtenirOuCreer_DeuxAppels_RetourneLaMemeEntree()
    {
        using var factory = new ServiceTestFactory();
        var (_, enseignant, seance) = await PreparerSeanceAsync(factory);
        var service = CreerService(factory);

        var premier = await service.ObtenirOuCreerAsync(seance.Id, enseignant.ApplicationUserId);
        var second = await service.ObtenirOuCreerAsync(seance.Id, enseignant.ApplicationUserId);

        Assert.Equal(premier.Valeur!.Id, second.Valeur!.Id);

        using var verification = factory.NouveauContexte();
        Assert.Equal(1, await verification.EntreesCahier.CountAsync());
    }

    [Fact]
    public async Task ObtenirOuCreer_AutreEnseignant_Refuse()
    {
        using var factory = new ServiceTestFactory();
        var (_, _, seance) = await PreparerSeanceAsync(factory);
        var autre = await factory.CreerEnseignantAsync("autre@ecampus.local", "Autre", "Prof");
        var service = CreerService(factory);

        var resultat = await service.ObtenirOuCreerAsync(seance.Id, autre.ApplicationUserId);

        Assert.False(resultat.Succes);

        using var verification = factory.NouveauContexte();
        Assert.Empty(await verification.EntreesCahier.ToListAsync());
    }

    [Fact]
    public async Task ObtenirOuCreer_SansAffectation_Refuse()
    {
        using var factory = new ServiceTestFactory();
        var programme = await factory.CreerProgrammeAsync();
        var enseignant = await factory.CreerEnseignantAsync();
        var seance = await factory.CreerSeanceAsync(programme, enseignant);
        var service = CreerService(factory);

        var resultat = await service.ObtenirOuCreerAsync(seance.Id, enseignant.ApplicationUserId);

        Assert.False(resultat.Succes);
    }

    [Fact]
    public async Task ObtenirOuCreer_AffectationExpiree_Refuse()
    {
        using var factory = new ServiceTestFactory();
        var programme = await factory.CreerProgrammeAsync();
        var enseignant = await factory.CreerEnseignantAsync();
        await factory.CreerAffectationAsync(
            enseignant.Id, programme.Id,
            dateDebut: new DateTime(2026, 9, 1),
            dateFin: new DateTime(2026, 9, 30));
        var seance = await factory.CreerSeanceAsync(programme, enseignant, new DateTime(2026, 10, 5));
        var service = CreerService(factory);

        var resultat = await service.ObtenirOuCreerAsync(seance.Id, enseignant.ApplicationUserId);

        Assert.False(resultat.Succes);
    }

    [Fact]
    public async Task ObtenirOuCreer_CompteSansEnseignant_Refuse()
    {
        using var factory = new ServiceTestFactory();
        var (_, _, seance) = await PreparerSeanceAsync(factory);
        var service = CreerService(factory);

        var resultat = await service.ObtenirOuCreerAsync(seance.Id, "compte-inexistant");

        Assert.False(resultat.Succes);
    }

    [Fact]
    public async Task Enregistrer_Brouillon_MetAJourLesChamps()
    {
        using var factory = new ServiceTestFactory();
        var (_, enseignant, seance) = await PreparerSeanceAsync(factory);
        var service = CreerService(factory);
        var entree = await service.ObtenirOuCreerAsync(seance.Id, enseignant.ApplicationUserId);

        var resultat = await service.EnregistrerAsync(
            entree.Valeur!.Id, enseignant.ApplicationUserId,
            "Introduction aux graphes", "Exercices 1 à 5", "Parcours en profondeur");

        Assert.True(resultat.Succes);

        using var verification = factory.NouveauContexte();
        var relue = await verification.EntreesCahier.FirstAsync(e => e.Id == entree.Valeur.Id);
        Assert.Equal("Introduction aux graphes", relue.ContenuEnseigne);
        Assert.Equal("Exercices 1 à 5", relue.ActivitesRealisees);
        Assert.Equal(StatutCahier.EnPreparation, relue.Statut);
    }

    [Fact]
    public async Task Enregistrer_EntreeValidee_Refuse()
    {
        using var factory = new ServiceTestFactory();
        var (_, enseignant, seance) = await PreparerSeanceAsync(factory);
        var service = CreerService(factory);
        var entree = await service.ObtenirOuCreerAsync(seance.Id, enseignant.ApplicationUserId);
        await DefinirStatutAsync(factory, entree.Valeur!.Id, StatutCahier.Valide);

        var resultat = await service.EnregistrerAsync(
            entree.Valeur.Id, enseignant.ApplicationUserId, "Modification interdite", null, null);

        Assert.False(resultat.Succes);

        using var verification = factory.NouveauContexte();
        var relue = await verification.EntreesCahier.FirstAsync(e => e.Id == entree.Valeur.Id);
        Assert.Equal(string.Empty, relue.ContenuEnseigne);
    }

    [Fact]
    public async Task Enregistrer_EntreeRetournee_AutoriseLaCorrection()
    {
        using var factory = new ServiceTestFactory();
        var (_, enseignant, seance) = await PreparerSeanceAsync(factory);
        var service = CreerService(factory);
        var entree = await service.ObtenirOuCreerAsync(seance.Id, enseignant.ApplicationUserId);
        await DefinirStatutAsync(factory, entree.Valeur!.Id, StatutCahier.Retourne);

        var resultat = await service.EnregistrerAsync(
            entree.Valeur.Id, enseignant.ApplicationUserId, "Contenu corrigé", null, null);

        Assert.True(resultat.Succes);

        using var verification = factory.NouveauContexte();
        var relue = await verification.EntreesCahier.FirstAsync(e => e.Id == entree.Valeur.Id);
        Assert.Equal("Contenu corrigé", relue.ContenuEnseigne);
    }

    [Fact]
    public async Task Soumettre_ContenuVide_Refuse()
    {
        using var factory = new ServiceTestFactory();
        var (_, enseignant, seance) = await PreparerSeanceAsync(factory);
        var service = CreerService(factory);
        var entree = await service.ObtenirOuCreerAsync(seance.Id, enseignant.ApplicationUserId);

        var resultat = await service.SoumettreAsync(entree.Valeur!.Id, enseignant.ApplicationUserId);

        Assert.False(resultat.Succes);

        using var verification = factory.NouveauContexte();
        var relue = await verification.EntreesCahier.FirstAsync(e => e.Id == entree.Valeur.Id);
        Assert.Equal(StatutCahier.EnPreparation, relue.Statut);
        Assert.Null(relue.DateSoumission);
    }

    [Fact]
    public async Task Soumettre_ContenuRempli_PasseEnAttente()
    {
        using var factory = new ServiceTestFactory();
        var (_, enseignant, seance) = await PreparerSeanceAsync(factory);
        var service = CreerService(factory);
        var entree = await service.ObtenirOuCreerAsync(seance.Id, enseignant.ApplicationUserId);
        await service.EnregistrerAsync(
            entree.Valeur!.Id, enseignant.ApplicationUserId, "Les arbres binaires", null, null);

        var resultat = await service.SoumettreAsync(entree.Valeur.Id, enseignant.ApplicationUserId);

        Assert.True(resultat.Succes);

        using var verification = factory.NouveauContexte();
        var relue = await verification.EntreesCahier.FirstAsync(e => e.Id == entree.Valeur.Id);
        Assert.Equal(StatutCahier.EnAttente, relue.Statut);
        Assert.NotNull(relue.DateSoumission);
    }

    [Fact]
    public async Task Soumettre_DejaEnAttente_Refuse()
    {
        using var factory = new ServiceTestFactory();
        var (_, enseignant, seance) = await PreparerSeanceAsync(factory);
        var service = CreerService(factory);
        var entree = await service.ObtenirOuCreerAsync(seance.Id, enseignant.ApplicationUserId);
        await service.EnregistrerAsync(
            entree.Valeur!.Id, enseignant.ApplicationUserId, "Contenu", null, null);
        await service.SoumettreAsync(entree.Valeur.Id, enseignant.ApplicationUserId);

        var resultat = await service.SoumettreAsync(entree.Valeur.Id, enseignant.ApplicationUserId);

        Assert.False(resultat.Succes);
    }
}