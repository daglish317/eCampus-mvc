using eCampus.web.Common;
using eCampus.web.Models.EAcademie;
using eCampus.web.Services.Admin;
using eCampus.web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace eCampus.web.Controllers;

[Authorize(Roles = Roles.AdministrateurSysteme)]
public class AccountsController : Controller
{
    private readonly CompteService _comptes;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<AccountsController> _logger;

    public AccountsController(
        CompteService comptes,
        UserManager<ApplicationUser> userManager,
        ILogger<AccountsController> logger)
    {
        _comptes = comptes;
        _userManager = userManager;
        _logger = logger;
    }

    // GET: /Accounts
    public async Task<IActionResult> Index()
    {
        ViewBag.IdentifiantCourant = _userManager.GetUserId(User);
        return View(await _comptes.ListerComptesAsync());
    }

    // GET: /Accounts/CreateEnseignant
    [HttpGet]
    public IActionResult CreateEnseignant()
        => View(new CreateCompteViewModel { Role = Roles.Enseignant });

    // POST: /Accounts/CreateEnseignant
    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> CreateEnseignant(CreateCompteViewModel model)
        => Creer(model, Roles.Enseignant);

    // GET: /Accounts/CreateResponsable
    [HttpGet]
    public IActionResult CreateResponsable()
        => View(new CreateCompteViewModel { Role = Roles.ResponsablePedagogique });

    // POST: /Accounts/CreateResponsable
    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> CreateResponsable(CreateCompteViewModel model)
        => Creer(model, Roles.ResponsablePedagogique);

    // POST: /Accounts/Desactiver
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Desactiver(string id)
    {
        var acteur = _userManager.GetUserId(User)!;
        var resultat = await _comptes.DesactiverAsync(id, acteur);

        if (!resultat.Succes)
        {
            _logger.LogWarning("Désactivation refusée. Cible {Cible}, acteur {Acteur}, motif {Motif}",
                id, acteur, resultat.MessageErreur);
            TempData["Error"] = resultat.MessageErreur;
            return RedirectToAction(nameof(Index));
        }

        _logger.LogInformation("Compte désactivé. Cible {Cible}, acteur {Acteur}", id, acteur);
        TempData["Success"] = "Le compte a été désactivé. Il ne peut plus se connecter.";
        return RedirectToAction(nameof(Index));
    }

    // POST: /Accounts/Reactiver
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reactiver(string id)
    {
        var acteur = _userManager.GetUserId(User)!;
        var resultat = await _comptes.ReactiverAsync(id, acteur);

        if (!resultat.Succes)
        {
            _logger.LogWarning("Réactivation refusée. Cible {Cible}, acteur {Acteur}, motif {Motif}",
                id, acteur, resultat.MessageErreur);
            TempData["Error"] = resultat.MessageErreur;
            return RedirectToAction(nameof(Index));
        }

        _logger.LogInformation("Compte réactivé. Cible {Cible}, acteur {Acteur}", id, acteur);
        TempData["Success"] = "Le compte a été réactivé.";
        return RedirectToAction(nameof(Index));
    }

    // ---------- Cœur commun ----------

    private async Task<IActionResult> Creer(CreateCompteViewModel model, string role)
    {
        model.Role = role;
        var vue = role == Roles.Enseignant ? nameof(CreateEnseignant) : nameof(CreateResponsable);
        var acteur = _userManager.GetUserId(User)!;

        if (!ModelState.IsValid)
            return VueSansSecrets(vue, model);

        var resultat = role == Roles.Enseignant
            ? await _comptes.CreerEnseignantAsync(model.Nom, model.Prenom, model.Email, model.MotDePasse)
            : await _comptes.CreerResponsablePedagogiqueAsync(model.Nom, model.Prenom, model.Email, model.MotDePasse);

        if (!resultat.Succes)
        {
            foreach (var erreur in resultat.Erreurs)
                ModelState.AddModelError(string.Empty, erreur);

            // Aucun mot de passe dans les logs : uniquement le rôle et l'acteur
            _logger.LogWarning("Création de compte {Role} refusée pour l'acteur {Acteur}", role, acteur);
            return VueSansSecrets(vue, model);
        }

        _logger.LogInformation("Compte {Role} créé. Cible {Cible}, acteur {Acteur}", role, resultat.Valeur, acteur);

        if (resultat.Avertissement is not null)
            TempData["Warning"] = resultat.Avertissement;

        TempData["Success"] = $"Le compte {role} a été créé. La personne devra changer son mot de passe à la première connexion.";
        return RedirectToAction(nameof(Index));
    }

    // Un mot de passe ne repart jamais vers le HTML
    private IActionResult VueSansSecrets(string vue, CreateCompteViewModel model)
    {
        model.MotDePasse = string.Empty;
        model.Confirmation = string.Empty;
        return View(vue, model);
    }
}