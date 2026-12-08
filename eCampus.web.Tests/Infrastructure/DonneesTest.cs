using eCampus.web.Common;
using eCampus.web.Models.EAcademie;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace eCampus.web.Tests.Infrastructure;

// Fabrique les données e-Académie minimales dont les tests e-TextBook ont besoin
public static class DonneesTest
{
    // Crée un programme complet (année, semestre, niveau, matière, programme).
    // Réutilise le référentiel existant pour respecter RG01.1 (une seule année active).
    public static async Task<Programme> CreerProgrammeAsync(
        this ServiceTestFactory factory,
        string libelleMatiere = "Algorithmique",
        string codeMatiere = "ALG101")
    {
        var context = factory.Context;

        var annee = await context.AnneesAcademiques.FirstOrDefaultAsync();
        if (annee is null)
        {
            annee = new AnneeAcademique
            {
                Libelle = "2026-2027",
                DateDebut = new DateTime(2026, 9, 1),
                DateFin = new DateTime(2027, 6, 30),
                EstActive = true
            };
            context.AnneesAcademiques.Add(annee);
            await context.SaveChangesAsync();
        }

        var semestre = await context.Semestres.FirstOrDefaultAsync();
        if (semestre is null)
        {
            semestre = new Semestre
            {
                Libelle = "S1",
                DateDebut = new DateTime(2026, 9, 1),
                DateFin = new DateTime(2027, 1, 31),
                AnneeAcademiqueId = annee.Id
            };
            context.Semestres.Add(semestre);
            await context.SaveChangesAsync();
        }

        var niveau = await context.Niveaux.FirstOrDefaultAsync();
        if (niveau is null)
        {
            niveau = new Niveau { Libelle = "Licence 3" };
            context.Niveaux.Add(niveau);
            await context.SaveChangesAsync();
        }

        var matiere = new Matiere { Libelle = libelleMatiere, Code = codeMatiere };

        var programme = new Programme
        {
            Matiere = matiere,
            NiveauId = niveau.Id,
            SemestreId = semestre.Id,
            AnneeAcademiqueId = annee.Id,
            DateEffet = new DateTime(2026, 9, 1),
            EstActif = true
        };

        context.Programmes.Add(programme);
        await context.SaveChangesAsync();

        return programme;
    }

    // Crée un compte utilisateur et l'entité Enseignant liée
    public static async Task<Enseignant> CreerEnseignantAsync(
        this ServiceTestFactory factory,
        string email = "enseignant@ecampus.local",
        string nom = "Diallo",
        string prenom = "Mamadou")
    {
        var utilisateur = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            Nom = nom,
            Prenom = prenom
        };

        var creation = await factory.UserManager.CreateAsync(utilisateur, "Enseignant@2026!");
        if (!creation.Succeeded)
            throw new InvalidOperationException(
                "Échec de création du compte de test : " +
                string.Join(", ", creation.Errors.Select(e => e.Description)));

        var enseignant = new Enseignant { ApplicationUserId = utilisateur.Id };
        factory.Context.Enseignants.Add(enseignant);
        await factory.Context.SaveChangesAsync();

        return enseignant;
    }

    // Crée une affectation enseignant-programme (RG04.4 : période de validité)
    public static async Task<Affectation> CreerAffectationAsync(
        this ServiceTestFactory factory,
        int enseignantId,
        int programmeId,
        DateTime? dateDebut = null,
        DateTime? dateFin = null)
    {
        var affectation = new Affectation
        {
            EnseignantId = enseignantId,
            ProgrammeId = programmeId,
            DateDebut = dateDebut ?? new DateTime(2026, 9, 1),
            DateFin = dateFin
        };

        factory.Context.Affectations.Add(affectation);
        await factory.Context.SaveChangesAsync();

        return affectation;
    }

    // Crée une séance, avec le programme hebdomadaire requis
        // Crée une séance, avec le programme hebdomadaire requis
    public static async Task<Seance> CreerSeanceAsync(
        this ServiceTestFactory factory,
        Programme programme,
        Enseignant enseignant,
        DateTime? date = null,
        bool estPubliee = true,
        bool hebdoPublie = true)
    {
        var contexte = factory.Context;

        var hebdomadaire = await contexte.ProgrammesHebdomadaires.FirstOrDefaultAsync();
        if (hebdomadaire is null)
        {
            hebdomadaire = new ProgrammeHebdomadaire
            {
                AnneeAcademiqueId = programme.AnneeAcademiqueId,
                NiveauId = programme.NiveauId,
                CheminFichier = "uploads/programmes/test.pdf",
                DateImport = new DateTime(2026, 9, 1),
                EstPubliee = hebdoPublie
            };
            contexte.ProgrammesHebdomadaires.Add(hebdomadaire);
            await contexte.SaveChangesAsync();
        }

        var seance = new Seance
        {
            ProgrammeId = programme.Id,
            EnseignantId = enseignant.Id,
            Date = date ?? new DateTime(2026, 10, 5),
            HeureDebut = new TimeSpan(8, 0, 0),
            Duree = new TimeSpan(2, 0, 0),
            Salle = "A101",
            EstPubliee = estPubliee,
            ProgrammeHebdomadaireId = hebdomadaire.Id
        };

        contexte.Seances.Add(seance);
        await contexte.SaveChangesAsync();

        return seance;
    }

    // Crée un compte responsable pédagogique avec son rôle
    public static async Task<ApplicationUser> CreerResponsablePedagogiqueAsync(
        this ServiceTestFactory factory,
        string email = "responsable@ecampus.local",
        string nom = "Sow",
        string prenom = "Aminata")
    {
        var utilisateur = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            Nom = nom,
            Prenom = prenom
        };

        var creation = await factory.UserManager.CreateAsync(utilisateur, "Responsable@2026!");
        if (!creation.Succeeded)
            throw new InvalidOperationException(
                "Échec de création du compte responsable : " +
                string.Join(", ", creation.Errors.Select(e => e.Description)));

        if (!await factory.RoleManager.RoleExistsAsync(Roles.ResponsablePedagogique))
            await factory.RoleManager.CreateAsync(new IdentityRole(Roles.ResponsablePedagogique));

        await factory.UserManager.AddToRoleAsync(utilisateur, Roles.ResponsablePedagogique);

        return utilisateur;
    }
}