using System.Diagnostics;
using System.Security.Claims;
using eCampus.web.Common;
using eCampus.web.Models;
using eCampus.web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace eCampus.web.Controllers;

public class HomeController : Controller
{
    private readonly IAccountService _accounts;
    private readonly UserManager<ApplicationUser> _userManager;

    public HomeController(IAccountService accounts, UserManager<ApplicationUser> userManager)
    {
        _accounts = accounts;
        _userManager = userManager;
    }

    [AllowAnonymous]
    public IActionResult Index()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction(nameof(Dashboard));
        return View();
    }

    [Authorize]
    public async Task<IActionResult> Dashboard()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        if (User.IsInRole(AppRoles.AdminSysteme))
            return RedirectToAction(nameof(AdminDashboard));
        if (User.IsInRole(AppRoles.ResponsablePedagogique))
            return RedirectToAction(nameof(ResponsableDashboard));
        if (User.IsInRole(AppRoles.Enseignant))
            return RedirectToAction(nameof(EnseignantDashboard));
        if (User.IsInRole(AppRoles.Etudiant))
            return RedirectToAction(nameof(EtudiantDashboard));

        return View("NoRole");
    }

    [Authorize(Roles = AppRoles.AdminSysteme)]
    public async Task<IActionResult> AdminDashboard()
    {
        var vm = await _accounts.GetAdminDashboardAsync();
        return View(vm);
    }

    [Authorize(Roles = AppRoles.ResponsablePedagogique)]
    public IActionResult ResponsableDashboard()
    {
        return View();
    }

    [Authorize(Roles = AppRoles.Enseignant)]
    public IActionResult EnseignantDashboard()
    {
        return View();
    }

    [Authorize(Roles = AppRoles.Etudiant)]
    public IActionResult EtudiantDashboard()
    {
        return View();
    }

    [AllowAnonymous]
    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
