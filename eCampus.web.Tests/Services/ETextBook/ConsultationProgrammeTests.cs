using eCampus.web.Services.ETextBook;
using eCampus.web.Tests.Infrastructure;

namespace eCampus.web.Tests.Services.ETextBook;

public class ConsultationProgrammeTests
{
    [Fact]
    public async Task ListerProgrammes_RetourneLesProgrammesAvecLibelles()
    {
        using var factory = new ServiceTestFactory();
        await factory.CreerProgrammeAsync();
        await factory.CreerProgrammeAsync("Base de données", "BDD201");

        var service = new ConsultationCahierService(factory.Context);
        var programmes = await service.ListerProgrammesAsync();

        Assert.Equal(2, programmes.Count);
        Assert.Contains(programmes, p => p.Matiere == "Algorithmique" && p.CodeMatiere == "ALG101");
        Assert.Contains(programmes, p => p.Matiere == "Base de données");
        Assert.All(programmes, p => Assert.Equal("Licence 3", p.Niveau));
    }

    [Fact]
    public async Task ObtenirProgramme_Existant_RetourneLesLibelles()
    {
        using var factory = new ServiceTestFactory();
        var programme = await factory.CreerProgrammeAsync();

        var service = new ConsultationCahierService(factory.Context);
        var ligne = await service.ObtenirProgrammeAsync(programme.Id);

        Assert.NotNull(ligne);
        Assert.Equal("Algorithmique", ligne!.Matiere);
        Assert.Equal("S1", ligne.Semestre);
        Assert.Equal("2026-2027", ligne.AnneeAcademique);
    }

    [Fact]
    public async Task ObtenirProgramme_Inexistant_RetourneNull()
    {
        using var factory = new ServiceTestFactory();
        var service = new ConsultationCahierService(factory.Context);

        var ligne = await service.ObtenirProgrammeAsync(9999);

        Assert.Null(ligne);
    }
}