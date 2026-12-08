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

    [HttpGet]
    public IActionResult CreateEnseignant()
        => View(new CreateCompteViewModel { Role = Roles.Enseignant });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> CreateEnseignant(CreateCompteViewModel model)
        => Creer(model, Roles.Enseignant);

    [HttpGet]
    public IActionResult CreateResponsable()
        => View(new CreateCompteViewModel { Role = Roles.ResponsablePedagogique });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> CreateResponsable(CreateCompteViewModel model)
        => Creer(model, Roles.ResponsablePedagogique);

    [HttpGet]
    public IActionResult CreateEtudiant()
        => View(new CreateCompteViewModel { Role = Roles.Etudiant });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> CreateEtudiant(CreateCompteViewModel model)
        => Creer(model, Roles.Etudiant);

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
        // Le rôle vient de l'action appelée, jamais du champ caché du formulaire
        model.Role = role;
        var acteur = _userManager.GetUserId(User)!;

        if (!ModelState.IsValid)
            return VueSansSecrets(role, model);

        var resultat = await CreerSelonRole(model, role);

        if (!resultat.Succes)
        {
            foreach (var erreur in resultat.Erreurs)
                ModelState.AddModelError(string.Empty, erreur);

            _logger.LogWarning("Création de compte {Role} refusée pour l'acteur {Acteur}", role, acteur);
            return VueSansSecrets(role, model);
        }

        _logger.LogInformation("Compte {Role} créé. Cible {Cible}, acteur {Acteur}", role, resultat.Valeur, acteur);

        if (resultat.Avertissement is not null)
            TempData["Warning"] = resultat.Avertissement;

        TempData["Success"] = $"Le compte {role} a été créé. La personne devra changer son mot de passe à la première connexion.";
        return RedirectToAction(nameof(Index));
    }

    private Task<Resultat<string>> CreerSelonRole(CreateCompteViewModel model, string role) => role switch
    {
        Roles.Enseignant => _comptes.CreerEnseignantAsync(
            model.Nom, model.Prenom, model.Email, model.MotDePasse),

        Roles.ResponsablePedagogique => _comptes.CreerResponsablePedagogiqueAsync(
            model.Nom, model.Prenom, model.Email, model.MotDePasse),

        Roles.Etudiant => _comptes.CreerEtudiantAsync(
            model.Nom, model.Prenom, model.Email, model.MotDePasse, model.Matricule ?? string.Empty),

        _ => Task.FromResult(Resultat<string>.Echec("Rôle inconnu."))
    };

    private IActionResult VueSansSecrets(string role, CreateCompteViewModel model)
    {
        model.MotDePasse = string.Empty;
        model.Confirmation = string.Empty;

        var vue = role switch
        {
            Roles.Enseignant => nameof(CreateEnseignant),
            Roles.ResponsablePedagogique => nameof(CreateResponsable),
            _ => nameof(CreateEtudiant)
        };

        return View(vue, model);
    }
}