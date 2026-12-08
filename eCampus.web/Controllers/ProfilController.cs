using eCampus.web.Common;
using eCampus.web.Models.EAcademie;
using eCampus.web.Services.Profil;
using eCampus.web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace eCampus.web.Controllers;

[Authorize]
public class ProfilController : Controller
{
    private readonly MotDePasseService _motDePasse;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public ProfilController(
        MotDePasseService motDePasse,
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager)
    {
        _motDePasse = motDePasse;
        _userManager = userManager;
        _signInManager = signInManager;
    }

    // GET: /Profil/ChangerMotDePasse
    [HttpGet]
    public IActionResult ChangerMotDePasse()
    {
        return View(new ChangerMotDePasseViewModel { EstObligatoire = EstObligatoire() });
    }

    // POST: /Profil/ChangerMotDePasse
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangerMotDePasse(ChangerMotDePasseViewModel model)
    {
        if (!ModelState.IsValid)
            return VueAvecErreurs(model);

        var identifiant = _userManager.GetUserId(User)!;

        var resultat = await _motDePasse.ChangerAsync(
            identifiant, model.MotDePasseActuel, model.Nouveau, model.Confirmation);

        if (!resultat.Succes)
        {
            foreach (var erreur in resultat.Erreurs)
                ModelState.AddModelError(string.Empty, erreur);

            return VueAvecErreurs(model);
        }

        // Régénère le cookie : le claim passe à "0", le middleware laisse passer.
        // Sans cet appel, l'utilisateur resterait bloqué sur cette page.
        var utilisateur = await _userManager.FindByIdAsync(identifiant);
        await _signInManager.RefreshSignInAsync(utilisateur!);

        TempData["Success"] = "Votre mot de passe a été modifié.";
        return RedirectToAction("Index", "Home", new { area = "" });
    }

    private bool EstObligatoire()
        => User.FindFirst(ClaimsUtilisateur.DoitChangerMotDePasse)?.Value == "1";

    // On ne renvoie jamais un mot de passe vers la vue, même en cas d'erreur
    private IActionResult VueAvecErreurs(ChangerMotDePasseViewModel model)
    {
        model.MotDePasseActuel = string.Empty;
        model.Nouveau = string.Empty;
        model.Confirmation = string.Empty;
        model.EstObligatoire = EstObligatoire();

        return View(model);
    }
}