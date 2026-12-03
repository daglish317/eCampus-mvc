using eCampus.web.Services.ETextBook;

namespace eCampus.web.Areas.ETextBook.ViewModels;

public class SuiviProgrammeViewModel
{
    public LigneProgramme Programme { get; set; } = null!;
    public SuiviHeures Suivi { get; set; } = null!;
    public IReadOnlyList<LigneSeanceCahier> Seances { get; set; } = [];
}