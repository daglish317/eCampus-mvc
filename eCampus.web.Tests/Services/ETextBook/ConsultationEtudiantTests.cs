using eCampus.web.Models.EAcademie;
using eCampus.web.Models.ETextBook;
using eCampus.web.Services.ETextBook;
using eCampus.web.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace eCampus.web.Tests.Services.ETextBook;

public class ConsultationEtudiantTests
{
    // Inscrit un étudiant avec compte dans une classe du niveau existant
    private static async Task<Etudiant> CreerEtudiantInscritAsync(
        ServiceTestFactory factory,
        string email = "etudiant@saintjeaningenieur.org",
        string matricule = "ETU-001")
    {
        var contexte = factory.Context;
        var niveau = await contexte.Niveaux.FirstAsync();
        var annee = await contexte.AnneesAcademiques.FirstAsync(a => a.EstActive);

        var compte = new ApplicationUser
        {
            UserName = email, Email = email, EmailConfirmed = true,
            Nom = "Ba", Prenom = "Fatou"
        };
        await factory.UserManager.CreateAsync(compte, "Etudiant@2026!");

        var etudiant = new Etudiant
        {
            Matricule = matricule, Nom = "Ba", Prenom = "Fatou",
            ApplicationUserId = compte.Id
        };
        var classe = new Classe { Libelle = "L3-A", NiveauId = niveau.Id };
        contexte.Etudiants.Add(etudiant);
        contexte.Classes.Add(classe);
        await contexte.SaveChangesAsync();

        contexte.Inscriptions.Add(new Inscription
        {
            EtudiantId = etudiant.Id, ClasseId = classe.Id, AnneeAcademiqueId = annee.Id
        });
        await contexte.SaveChangesAsync();

        return etudiant;
    }

    // Crée une séance et son entrée dans un statut donné
    private static async Task CreerCahierAsync(
        ServiceTestFactory factory, Programme programme, Enseignant enseignant, StatutCahier statut)
    {
        var seance = await factory.CreerSeanceAsync(programme, enseignant, DateTime.Today.AddDays(-7));
        var cahier = await new CahierTexteService(factory.Context).ObtenirOuCreerAsync(programme.Id);

        factory.Context.EntreesCahier.Add(new EntreeCahier
        {
            SeanceId = seance.Id,
            CahierTexteId = cahier.Valeur!.Id,
            EnseignantId = enseignant.Id,
            ContenuEnseigne = "Contenu enseigné",
            Statut = statut
        });
        await factory.Context.SaveChangesAsync();
    }

    [Fact]
    public async Task ListerCahiersEtudiant_RetourneLesCahiersValidesDeSonNiveau()
    {
        using var factory = new ServiceTestFactory();
        var programme = await factory.CreerProgrammeAsync();
        var enseignant = await factory.CreerEnseignantAsync();
        var etudiant = await CreerEtudiantInscritAsync(factory);
        await CreerCahierAsync(factory, programme, enseignant, StatutCahier.Valide);

        var service = new ConsultationCahierService(factory.Context);
        var lignes = await service.ListerCahiersEtudiantAsync(etudiant.ApplicationUserId!);

        var ligne = Assert.Single(lignes);
        Assert.Equal("Algorithmique", ligne.Matiere);
        Assert.Equal("Contenu enseigné", ligne.ContenuEnseigne);
    }

    [Theory]
    [InlineData(StatutCahier.EnPreparation)]
    [InlineData(StatutCahier.EnAttente)]
    [InlineData(StatutCahier.Retourne)]
    public async Task ListerCahiersEtudiant_NeRetournePasLesCahiersNonValides(StatutCahier statut)
    {
        using var factory = new ServiceTestFactory();
        var programme = await factory.CreerProgrammeAsync();
        var enseignant = await factory.CreerEnseignantAsync();
        var etudiant = await CreerEtudiantInscritAsync(factory);
        await CreerCahierAsync(factory, programme, enseignant, statut);

        var service = new ConsultationCahierService(factory.Context);
        var lignes = await service.ListerCahiersEtudiantAsync(etudiant.ApplicationUserId!);

        Assert.Empty(lignes);
    }

    [Fact]
    public async Task ListerCahiersEtudiant_NeRetournePasUnAutreNiveau()
    {
        using var factory = new ServiceTestFactory();
        var programmeL3 = await factory.CreerProgrammeAsync();
        var enseignant = await factory.CreerEnseignantAsync();
        var etudiant = await CreerEtudiantInscritAsync(factory);

        // Un programme dans un autre niveau, avec un cahier validé
        var contexte = factory.Context;
        var semestre = await contexte.Semestres.FirstAsync();
        var annee = await contexte.AnneesAcademiques.FirstAsync(a => a.EstActive);
        var master = new Niveau { Libelle = "Master 1" };
        contexte.Niveaux.Add(master);
        await contexte.SaveChangesAsync();

        var programmeM1 = new Programme
        {
            Matiere = new Matiere { Libelle = "Compilation", Code = "CMP501" },
            NiveauId = master.Id,
            SemestreId = semestre.Id,
            AnneeAcademiqueId = annee.Id,
            DateEffet = new DateTime(2026, 9, 1),
            EstActif = true
        };
        contexte.Programmes.Add(programmeM1);
        await contexte.SaveChangesAsync();

        await CreerCahierAsync(factory, programmeL3, enseignant, StatutCahier.Valide);
        await CreerCahierAsync(factory, programmeM1, enseignant, StatutCahier.Valide);

        var service = new ConsultationCahierService(factory.Context);
        var lignes = await service.ListerCahiersEtudiantAsync(etudiant.ApplicationUserId!);

        var ligne = Assert.Single(lignes);
        Assert.Equal("Algorithmique", ligne.Matiere);
    }

    [Fact]
    public async Task ListerCahiersEtudiant_SansInscription_RetourneVide()
    {
        using var factory = new ServiceTestFactory();
        var programme = await factory.CreerProgrammeAsync();
        var enseignant = await factory.CreerEnseignantAsync();
        var etudiant = await CreerEtudiantInscritAsync(factory);
        await CreerCahierAsync(factory, programme, enseignant, StatutCahier.Valide);

        // On retire l'inscription : état normal en début d'année
        var inscriptions = await factory.Context.Inscriptions.ToListAsync();
        factory.Context.Inscriptions.RemoveRange(inscriptions);
        await factory.Context.SaveChangesAsync();

        var service = new ConsultationCahierService(factory.Context);
        var lignes = await service.ListerCahiersEtudiantAsync(etudiant.ApplicationUserId!);

        Assert.Empty(lignes);
    }

    [Fact]
    public async Task ListerCahiersEtudiant_CompteSansEtudiant_RetourneVide()
    {
        using var factory = new ServiceTestFactory();
        await factory.CreerProgrammeAsync();
        var enseignant = await factory.CreerEnseignantAsync();

        var service = new ConsultationCahierService(factory.Context);
        var lignes = await service.ListerCahiersEtudiantAsync(enseignant.ApplicationUserId);

        Assert.Empty(lignes);
    }
}