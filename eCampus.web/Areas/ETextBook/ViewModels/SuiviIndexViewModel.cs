using eCampus.web.Services.ETextBook;

namespace eCampus.web.Areas.ETextBook.ViewModels;

public class SuiviIndexViewModel
{
    public IReadOnlyList<LigneAnneeAcademique> Annees { get; set; } = [];
    public int? AnneeSelectionneeId { get; set; }
    public IReadOnlyList<LigneProgramme> Programmes { get; set; } = [];
}