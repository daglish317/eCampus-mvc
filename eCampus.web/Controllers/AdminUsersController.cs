using System.Security.Claims;
using eCampus.web.Common;
using eCampus.web.Services;
using eCampus.web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eCampus.web.Controllers;

[Authorize(Roles = AppRoles.AdminSysteme)]
public class AdminUsersController : Controller
{
    private readonly IAccountService _accounts;

    public AdminUsersController(IAccountService accounts)
    {
        _accounts = accounts;
    }

    // Remarque 2 + 3 : Index accepte role et search
    [HttpGet]
    public async Task<IActionResult> Index(string? role, string? search)
    {
        var users = await _accounts.GetAllUsersAsync();

        // Filtrage par rôle
        if (!string.IsNullOrWhiteSpace(role) && AppRoles.All.Contains(role))
        {
            users = users.Where(u => u.Roles.Contains(role)).ToList();
            ViewData["CurrentRole"] = role;
        }
        else
        {
            ViewData["CurrentRole"] = null;
        }

        // Filtrage texte (nom, prénom, email)
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            users = users.Where(u =>
                u.Nom.ToLowerInvariant().Contains(term) ||
                u.Prenom.ToLowerInvariant().Contains(term) ||
                u.Email.ToLowerInvariant().Contains(term) ||
                ($"{u.Prenom} {u.Nom}").ToLowerInvariant().Contains(term)
            ).ToList();
            ViewData["CurrentSearch"] = search;
        }
        else
        {
            ViewData["CurrentSearch"] = null;
        }

        return View(users);
    }

    // Remarque 1 : page de sélection de rôle
    [HttpGet]
    public IActionResult ChooseRole() => View();

    // Remarque 1 : Create sécurisé (redirige vers Index si rôle manquant/invalide)
    [HttpGet]
    public IActionResult Create(string? role)
    {
        if (!AppRoles.All.Contains(role))
            return RedirectToAction(nameof(ChooseRole)); // au lieu de TempData["Error"] + Index

        ViewData["Role"] = role;
        return View(new CreateUserVm());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string role, CreateUserVm vm)
    {
        if (!AppRoles.All.Contains(role)) return BadRequest("Rôle invalide.");
        ViewData["Role"] = role;
        if (!ModelState.IsValid) return View(vm);

        var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var result = await _accounts.CreateUserAsync(vm, role, adminId);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Erreur.");
            return View(vm);
        }

        TempData["Success"] = "Compte créé avec succès.";
        if (!string.IsNullOrWhiteSpace(result.Warning))
            TempData["Warning"] = result.Warning;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActivation(string id, bool activate)
    {
        var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var result = await _accounts.ToggleActivationAsync(id, adminId, activate);
        if (!result.Succeeded)
            TempData["Error"] = result.Error;
        else
            TempData["Success"] = activate ? "Compte réactivé." : "Compte désactivé.";
        return RedirectToAction(nameof(Index));
    }
}