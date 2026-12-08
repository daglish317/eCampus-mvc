using System.Security.Claims;
using eCampus.web.Common;
using eCampus.web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eCampus.web.Controllers;

[Authorize]
public class CahierTexteController : Controller
{
    private readonly ICahierTexteService _svc;
    public CahierTexteController(ICahierTexteService svc) => _svc = svc;

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // ENSEIGNANT
    [Authorize(Roles = AppRoles.Enseignant)]
    public async Task<IActionResult> MesSeances()
    {
        var seances = await _svc.GetSeancesEnseignantAsync(UserId);
        return View(seances);
    }

    [Authorize(Roles = AppRoles.Enseignant)]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Ouvrir(int seanceId)
    {
        var (result, entreeId) = await _svc.OuvrirOuCreerEntreeAsync(seanceId, UserId);
        if (!result.Succeeded)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction(nameof(MesSeances));
        }
        if (entreeId.HasValue)
            return RedirectToAction(nameof(Editer), new { id = entreeId.Value });

        return RedirectToAction(nameof(MesSeances));
    }

    [Authorize(Roles = AppRoles.Enseignant)]
    [HttpGet]
    public async Task<IActionResult> Editer(int id)
    {
        var entree = await _svc.GetEntreeByIdAsync(id);
        if (entree == null) return NotFound();
        // sécurité: seul titulaire/auteur
        if (entree.Seance.Enseignant.UserId != UserId)
            return Forbid();
        return View(entree);
    }

    [Authorize(Roles = AppRoles.Enseignant)]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Enregistrer(int id, string? contenuEnseigne, string? activitesRealisees, string? activitesPrevues)
    {
        var r = await _svc.EnregistrerBrouillonAsync(id, UserId, contenuEnseigne, activitesRealisees, activitesPrevues);
        TempData[r.Succeeded ? "Success" : "Error"] = r.Succeeded ? "Brouillon enregistré." : r.Error;
        return RedirectToAction(nameof(Editer), new { id });
    }

    [Authorize(Roles = AppRoles.Enseignant)]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Soumettre(int id)
    {
        var r = await _svc.SoumettreAsync(id, UserId);
        TempData[r.Succeeded ? "Success" : "Error"] = r.Succeeded ? "Entrée soumise au responsable pédagogique." : r.Error;
        return RedirectToAction(nameof(Editer), new { id });
    }

    // RESPONSABLE PEDAGOGIQUE
    [Authorize(Roles = AppRoles.ResponsablePedagogique)]
    public async Task<IActionResult> ValidationIndex()
    {
        var list = await _svc.GetFileValidationAsync();
        return View(list);
    }

    [Authorize(Roles = AppRoles.ResponsablePedagogique)]
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var entree = await _svc.GetEntreeByIdAsync(id);
        if (entree == null) return NotFound();
        return View(entree);
    }

    [Authorize(Roles = AppRoles.ResponsablePedagogique)]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Valider(int id)
    {
        var r = await _svc.ValiderAsync(id, UserId);
        TempData[r.Succeeded ? "Success" : "Error"] = r.Succeeded ? "Entrée validée." : r.Error;
        return RedirectToAction(nameof(ValidationIndex));
    }

    [Authorize(Roles = AppRoles.ResponsablePedagogique)]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Retourner(int id, string commentaire)
    {
        var r = await _svc.RetournerAsync(id, UserId, commentaire);
        TempData[r.Succeeded ? "Success" : "Error"] = r.Succeeded ? "Entrée retournée à l'enseignant." : r.Error;
        return RedirectToAction(nameof(Details), new { id });
    }

    // ETUDIANT
    [Authorize(Roles = AppRoles.Etudiant)]
    public async Task<IActionResult> Consultation()
    {
        var entries = await _svc.GetConsultationEtudiantAsync(UserId);
        return View(entries);
    }
}
