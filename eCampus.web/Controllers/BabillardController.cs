using System.Security.Claims;
using eCampus.web.Common;
using eCampus.web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eCampus.web.Controllers;

[Authorize]
public class BabillardController : Controller
{
    private readonly IBabillardService _svc;
    public BabillardController(IBabillardService svc) => _svc = svc;

    public async Task<IActionResult> Index() => View(await _svc.GetAllAsync());

    [Authorize(Roles = AppRoles.ResponsablePedagogique)]
    public IActionResult Manage() => RedirectToAction(nameof(Index));

    [Authorize(Roles = AppRoles.ResponsablePedagogique)]
    [HttpGet]
    public IActionResult Create() => View();

    [Authorize(Roles = AppRoles.ResponsablePedagogique)]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string titre, string contenu)
    {
        var r = await _svc.PublierAsync(titre, contenu, User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (!r.Succeeded) { ModelState.AddModelError("", r.Error!); return View(); }
        TempData["Success"] = "Annonce publiée.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = AppRoles.ResponsablePedagogique)]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var r = await _svc.SupprimerAsync(id);
        TempData[r.Succeeded ? "Success" : "Error"] = r.Succeeded ? "Annonce supprimée." : r.Error;
        return RedirectToAction(nameof(Index));
    }
}
