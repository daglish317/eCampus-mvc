using eCampus.web.Common;
using eCampus.web.Models.EAcademie;
using eCampus.web.Services.Admin;
using eCampus.web.ViewModels.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace eCampus.web.Controllers;

[Authorize(Roles = Roles.AdministrateurSysteme)]
public class AccountsController : Controller
{
    private readonly CompteService _compteService;

    public AccountsController(CompteService compteService)
    {
        _compteService = compteService;
    }

    // GET: Accounts/CreateEnseignant
    public IActionResult CreateEnseignant() => View();

    // POST: Accounts/CreateEnseignant
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateEnseignant(CreateEnseignantViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var resultat = await _compteService.CreerEnseignantAsync(
            model.Nom, model.Prenom, model.Email, model.Password);

        if (!resultat.Succes)
        {
            foreach (var erreur in resultat.Erreurs)
                ModelState.AddModelError(string.Empty, erreur);

            return View(model);
        }

        TempData["Success"] = $"L'enseignant {model.Nom} {model.Prenom} a été créé avec succès.";
        return RedirectToAction("Index", "Home");
    }
}