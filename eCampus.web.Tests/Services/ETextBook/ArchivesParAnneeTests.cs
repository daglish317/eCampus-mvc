using eCampus.web.Models.EAcademie;
using eCampus.web.Services.ETextBook;
using eCampus.web.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace eCampus.web.Tests.Services.ETextBook;

public class ArchivesParAnneeTests
{
    [Fact]
    public async Task ListerAnneesAcademiques_RetourneLesAnneesDeLaPlusRecente()
    {
        using var factory = new ServiceTestFactory();
        await factory.CreerProgrammeAsync();

        var service = new ConsultationCahierService(factory.Context);
        var annees = await service.ListerAnneesAcademiquesAsync();

        Assert.Single(annees);
        Assert.Equal("2026-2027", annees[0].Libelle);
        Assert.True(annees[0].EstActive);
    }

    [Fact]
    public async Task ListerProgrammes_SansFiltre_RetourneToutesLesAnnees()
    {
        using var factory = new ServiceTestFactory();
        await factory.CreerProgrammeAsync();
        await CreerProgrammeArchiveAsync(factory);

        var service = new ConsultationCahierService(factory.Context);
        var programmes = await service.ListerProgrammesAsync();

        Assert.Equal(2, programmes.Count);
    }

    [Fact]
    public async Task ListerProgrammes_FiltreParAnnee_RetourneSeulementCetteAnnee()
    {
        using var factory = new ServiceTestFactory();
        await factory.CreerProgrammeAsync();
        var anneeArchiveeId = await CreerProgrammeArchiveAsync(factory);

        var service = new ConsultationCahierService(factory.Context);
        var archives = await service.ListerProgrammesAsync(anneeArchiveeId);

        Assert.Single(archives);
        Assert.Equal("Réseaux", archives[0].Matiere);
        Assert.Equal("2025-2026", archives[0].AnneeAcademique);
        Assert.False(archives[0].EstActif);
    }

    // Crée une année archivée et son programme. EstActive = false respecte
    // l'index unique partiel : une seule année active à la fois.
    private static async Task<int> CreerProgrammeArchiveAsync(ServiceTestFactory factory)
    {
        var contexte = factory.Context;

        var annee = new AnneeAcademique
        {
            Libelle = "2025-2026",
            DateDebut = new DateTime(2025, 9, 1),
            DateFin = new DateTime(2026, 6, 30),
            EstActive = false
        };
        contexte.AnneesAcademiques.Add(annee);
        await contexte.SaveChangesAsync();

        var semestre = new Semestre
        {
            Libelle = "S1",
            DateDebut = new DateTime(2025, 9, 1),
            DateFin = new DateTime(2026, 1, 31),
            AnneeAcademiqueId = annee.Id
        };
        contexte.Semestres.Add(semestre);
        await contexte.SaveChangesAsync();

        var niveau = await contexte.Niveaux.FirstAsync();

        contexte.Programmes.Add(new Programme
        {
            Matiere = new Matiere { Libelle = "Réseaux", Code = "RES201" },
            NiveauId = niveau.Id,
            SemestreId = semestre.Id,
            AnneeAcademiqueId = annee.Id,
            DateEffet = new DateTime(2025, 9, 1),
            EstActif = false
        });
        await contexte.SaveChangesAsync();

        return annee.Id;
    }
}