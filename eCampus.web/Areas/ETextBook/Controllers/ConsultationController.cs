using eCampus.web.Common;
using eCampus.web.Models.EAcademie;
using eCampus.web.Services.ETextBook;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace eCampus.web.Areas.ETextBook.Controllers;

[Area("ETextBook")]
[Authorize(Roles = Roles.Etudiant)]
public class ConsultationController : Controller
{
    private readonly ConsultationCahierService _consultation;
    private readonly UserManager<ApplicationUser> _userManager;

    public ConsultationController(
        ConsultationCahierService consultation,
        UserManager<ApplicationUser> userManager)
    {
        _consultation = consultation;
        _userManager = userManager;
    }

    // GET: /ETextBook/Consultation
    // Lecture seule. Pas d'action Details : le contenu est affiché dans la liste,
    // ce qui élimine tout risque d'accès à un cahier arbitraire par son identifiant.
    public async Task<IActionResult> Index()
    {
        var cahiers = await _consultation.ListerCahiersEtudiantAsync(_userManager.GetUserId(User)!);
        return View(cahiers);
    }
}