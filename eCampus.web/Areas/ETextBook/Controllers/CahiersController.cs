using eCampus.web.Areas.ETextBook.ViewModels;
using eCampus.web.Common;
using eCampus.web.Models.EAcademie;
using eCampus.web.Models.ETextBook;
using eCampus.web.Services.ETextBook;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace eCampus.web.Areas.ETextBook.Controllers;

[Area("ETextBook")]
[Authorize(Roles = Roles.Enseignant)]
public class CahiersController : Controller
{
    private readonly ConsultationCahierService _consultation;
    private readonly EntreeCahierService _entrees;
    private readonly UserManager<ApplicationUser> _userManager;

    public CahiersController(
        ConsultationCahierService consultation,
        EntreeCahierService entrees,
        UserManager<ApplicationUser> userManager)
    {
        _consultation = consultation;
        _entrees = entrees;
        _userManager = userManager;
    }

    // GET: /ETextBook/Cahiers
    public async Task<IActionResult> Index()
    {
        var seances = await _consultation.ListerSeancesEnseignantAsync(IdentifiantUtilisateur());
        return View(seances);
    }

    // GET: /ETextBook/Cahiers/Remplir/5  (5 = id de la séance)
    public async Task<IActionResult> Remplir(int id)
    {
        var ouverture = await _entrees.ObtenirOuCreerAsync(id, IdentifiantUtilisateur());
        if (!ouverture.Succes)
        {
            TempData["Error"] = ouverture.MessageErreur;
            return RedirectToAction(nameof(Index));
        }

        var detail = await _consultation.ObtenirDetailAsync(ouverture.Valeur!.Id);
        if (detail is null)
            return NotFound();

        var model = new RemplirCahierViewModel
        {
            EntreeCahierId = detail.EntreeCahierId,
            SeanceId = detail.SeanceId,
            DateSeance = detail.DateSeance,
            Statut = detail.Statut,
            ContenuEnseigne = detail.ContenuEnseigne,
            ActivitesRealisees = detail.ActivitesRealisees,
            ActivitesPrevues = detail.ActivitesPrevues,
            CommentaireRetour = detail.Decisions
                .LastOrDefault(d => d.Decision == TypeDecisionCahier.RetourCorrection)?.Commentaire
        };

        return View(model);
    }

    // POST: /ETextBook/Cahiers/Enregistrer
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Enregistrer(RemplirCahierViewModel model)
    {
        if (!ModelState.IsValid)
            return View(nameof(Remplir), model);

        var resultat = await _entrees.EnregistrerAsync(
            model.EntreeCahierId, IdentifiantUtilisateur(),
            model.ContenuEnseigne, model.ActivitesRealisees, model.ActivitesPrevues);

        if (!resultat.Succes)
        {
            TempData["Error"] = resultat.MessageErreur;
            return RedirectToAction(nameof(Remplir), new { id = model.SeanceId });
        }

        TempData["Success"] = "Brouillon enregistré.";
        return RedirectToAction(nameof(Remplir), new { id = model.SeanceId });
    }

    // POST: /ETextBook/Cahiers/Soumettre
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Soumettre(int id)
    {
        var resultat = await _entrees.SoumettreAsync(id, IdentifiantUtilisateur());

        if (!resultat.Succes)
        {
            TempData["Error"] = resultat.MessageErreur;
            return RedirectToAction(nameof(Index));
        }

        TempData["Success"] = "Cahier soumis au responsable pédagogique.";
        return RedirectToAction(nameof(Index));
    }

    private string IdentifiantUtilisateur() => _userManager.GetUserId(User)!;
}