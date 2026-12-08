using eCampus.web.Common;
using eCampus.web.Models.EAcademie;
using eCampus.web.Services.Admin;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace eCampus.web.Data.Seed;

// Données de démonstration : comptes de test, référentiel académique, séances.
// À n'exécuter qu'en environnement de développement.
public static class DbSeederDeveloppement
{
    public static async Task InitialiserAsync(IServiceProvider services)
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        var compteService = services.GetRequiredService<CompteService>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var configuration = services.GetRequiredService<IConfiguration>();
        var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger("DbSeederDeveloppement");

        // --- 1. Comptes de test ---
        var emailEnseignant = configuration["Seed:EnseignantEmail"] ?? "enseignant@saintjeaningenieur.org";
        var motDePasseEnseignant = configuration["Seed:EnseignantPassword"] ?? "Enseignant@2026!";
        var emailResponsable = configuration["Seed:ResponsableEmail"] ?? "responsable@saintjeaningenieur.org";
        var motDePasseResponsable = configuration["Seed:ResponsablePassword"] ?? "Responsable@2026!";

        if (await userManager.FindByEmailAsync(emailEnseignant) is null)
        {
            var resultat = await compteService.CreerEnseignantAsync(
                "Diallo", "Mamadou", emailEnseignant, motDePasseEnseignant);

            if (resultat.Succes)
                logger.LogInformation("Compte enseignant de test créé : {Email}", emailEnseignant);
            else
                logger.LogError("Échec création enseignant : {Erreur}", resultat.MessageErreur);
        }

        if (await userManager.FindByEmailAsync(emailResponsable) is null)
        {
            var resultat = await compteService.CreerResponsablePedagogiqueAsync(
                "Sow", "Aminata", emailResponsable, motDePasseResponsable);

            if (resultat.Succes)
                logger.LogInformation("Compte responsable de test créé : {Email}", emailResponsable);
            else
                logger.LogError("Échec création responsable : {Erreur}", resultat.MessageErreur);
        }

        // --- 2. Référentiel académique minimal ---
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

        var matiere = await context.Matieres.FirstOrDefaultAsync();
        if (matiere is null)
        {
            matiere = new Matiere { Libelle = "Algorithmique", Code = "ALG301" };
            context.Matieres.Add(matiere);
            await context.SaveChangesAsync();
        }

        var programme = await context.Programmes.FirstOrDefaultAsync();
        if (programme is null)
        {
            programme = new Programme
            {
                MatiereId = matiere.Id,
                NiveauId = niveau.Id,
                SemestreId = semestre.Id,
                AnneeAcademiqueId = annee.Id,
                DateEffet = new DateTime(2026, 9, 1),
                EstActif = true
            };
            context.Programmes.Add(programme);
            await context.SaveChangesAsync();
        }

        // --- 3. Affectation de l'enseignant au programme ---
        var enseignant = await context.Enseignants
            .FirstOrDefaultAsync(e => e.ApplicationUser!.Email == emailEnseignant);

        if (enseignant != null &&
            !await context.Affectations.AnyAsync(a =>
                a.EnseignantId == enseignant.Id && a.ProgrammeId == programme.Id))
        {
            context.Affectations.Add(new Affectation
            {
                EnseignantId = enseignant.Id,
                ProgrammeId = programme.Id,
                DateDebut = new DateTime(2026, 9, 1),
                DateFin = null
            });
            await context.SaveChangesAsync();
        }

        // --- 4. Programme hebdomadaire et séances ---
        var hebdomadaire = await context.ProgrammesHebdomadaires.FirstOrDefaultAsync();
        if (hebdomadaire is null)
        {
            hebdomadaire = new ProgrammeHebdomadaire
            {
                AnneeAcademiqueId = annee.Id,
                NiveauId = niveau.Id,
                CheminFichier = "uploads/programmes/demo.pdf",
                DateImport = DateTime.UtcNow,
                EstPubliee = true
            };
            context.ProgrammesHebdomadaires.Add(hebdomadaire);
            await context.SaveChangesAsync();
        }

        if (enseignant != null && !await context.Seances.AnyAsync(s => s.ProgrammeId == programme.Id))
        {
            DateTime[] dates =
            [
                new DateTime(2026, 10, 5),
                new DateTime(2026, 10, 12),
                new DateTime(2026, 10, 19)
            ];

            foreach (var date in dates)
            {
                context.Seances.Add(new Seance
                {
                    ProgrammeId = programme.Id,
                    EnseignantId = enseignant.Id,
                    Date = date,
                    HeureDebut = new TimeSpan(8, 0, 0),
                    Duree = new TimeSpan(2, 0, 0),
                    Salle = "A101",
                    EstPubliee = true,
                    ProgrammeHebdomadaireId = hebdomadaire.Id
                });
            }

            await context.SaveChangesAsync();
            logger.LogInformation("3 séances de démonstration créées pour le programme {Id}", programme.Id);
        }
    }
}