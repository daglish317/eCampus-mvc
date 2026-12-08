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

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var users = await _accounts.GetAllUsersAsync();
        return View(users);
    }

    [HttpGet]
    public IActionResult Create(string role)
    {
        if (!AppRoles.All.Contains(role)) return BadRequest("Rôle invalide.");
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
