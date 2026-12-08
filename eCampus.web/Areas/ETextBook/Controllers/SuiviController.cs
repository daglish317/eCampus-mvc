using eCampus.web.Areas.ETextBook.ViewModels;
using eCampus.web.Common;
using eCampus.web.Services.ETextBook;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eCampus.web.Areas.ETextBook.Controllers;

[Area("ETextBook")]
[Authorize(Roles = Roles.ResponsablePedagogique)]
public class SuiviController : Controller
{
    private readonly ConsultationCahierService _consultation;

    public SuiviController(ConsultationCahierService consultation)
    {
        _consultation = consultation;
    }

    // GET: /ETextBook/Suivi?anneeId=2
    public async Task<IActionResult> Index(int? anneeId)
    {
        var model = new SuiviIndexViewModel
        {
            Annees = await _consultation.ListerAnneesAcademiquesAsync(),
            AnneeSelectionneeId = anneeId,
            Programmes = await _consultation.ListerProgrammesAsync(anneeId)
        };

        return View(model);
    }

    // GET: /ETextBook/Suivi/Programme/5
    public async Task<IActionResult> Programme(int id)
    {
        var programme = await _consultation.ObtenirProgrammeAsync(id);
        if (programme is null)
            return NotFound();

        var model = new SuiviProgrammeViewModel
        {
            Programme = programme,
            Suivi = await _consultation.CalculerSuiviAsync(id),
            Seances = await _consultation.ListerSeancesDuProgrammeAsync(id)
        };

        return View(model);
    }
}