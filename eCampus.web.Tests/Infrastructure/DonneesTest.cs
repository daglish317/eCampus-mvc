using eCampus.web.Models.EAcademie;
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
}