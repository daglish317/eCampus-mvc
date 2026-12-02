using eCampus.web.Areas.ETextBook.ViewModels;
using eCampus.web.Common;
using eCampus.web.Models.EAcademie;
using eCampus.web.Services.ETextBook;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace eCampus.web.Areas.ETextBook.Controllers;

[Area("ETextBook")]
[Authorize(Roles = Roles.ResponsablePedagogique)]
public class ValidationController : Controller
{
    private readonly ConsultationCahierService _consultation;
    private readonly DecisionCahierService _decision;
    private readonly UserManager<ApplicationUser> _userManager;

    public ValidationController(
        ConsultationCahierService consultation,
        DecisionCahierService decision,
        UserManager<ApplicationUser> userManager)
    {
        _consultation = consultation;
        _decision = decision;
        _userManager = userManager;
    }

    // GET: /ETextBook/Validation
    public async Task<IActionResult> Index()
    {
        var file = await _consultation.ListerEntreesEnAttenteAsync();
        return View(file);
    }

    // GET: /ETextBook/Validation/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var detail = await _consultation.ObtenirDetailAsync(id);
        if (detail is null)
            return NotFound();

        return View(detail);
    }

    // POST: /ETextBook/Validation/Valider
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Valider(int id)
    {
        var resultat = await _decision.ValiderAsync(id, IdentifiantUtilisateur());

        if (!resultat.Succes)
        {
            TempData["Error"] = resultat.MessageErreur;
            return RedirectToAction(nameof(Details), new { id });
        }

        TempData["Success"] = "Le cahier a été validé.";
        return RedirectToAction(nameof(Index));
    }

    // POST: /ETextBook/Validation/Retourner
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Retourner(RetourCahierViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .FirstOrDefault() ?? "Commentaire invalide.";

            return RedirectToAction(nameof(Details), new { id = model.EntreeCahierId });
        }

        var resultat = await _decision.RetournerAsync(
            model.EntreeCahierId, IdentifiantUtilisateur(), model.Commentaire);

        if (!resultat.Succes)
        {
            TempData["Error"] = resultat.MessageErreur;
            return RedirectToAction(nameof(Details), new { id = model.EntreeCahierId });
        }

        TempData["Success"] = "Le cahier a été retourné pour correction.";
        return RedirectToAction(nameof(Index));
    }

    private string IdentifiantUtilisateur() => _userManager.GetUserId(User)!;
}