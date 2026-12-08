using eCampus.web.Common;
using eCampus.web.Models;
using eCampus.web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace eCampus.web.Controllers;

public class AccountController : Controller
{
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<AccountController> _logger;

    public AccountController(
        SignInManager<ApplicationUser> signInManager,
        UserManager<ApplicationUser> userManager,
        ILogger<AccountController> logger)
    {
        _signInManager = signInManager;
        _userManager = userManager;
        _logger = logger;
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Dashboard", "Home");
        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginVm());
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginVm vm, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid) return View(vm);

        var email = vm.Email.Trim();
        if (!email.EndsWith(AppConstants.AllowedEmailDomain, StringComparison.OrdinalIgnoreCase))
        {
            ModelState.AddModelError(string.Empty, "Identifiants invalides.");
            return View(vm);
        }

        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "Identifiants invalides.");
            return View(vm);
        }

        if (!user.IsActive)
        {
            ModelState.AddModelError(string.Empty, "Ce compte est désactivé.");
            return View(vm);
        }

        var result = await _signInManager.PasswordSignInAsync(user.UserName!, vm.Password, vm.RememberMe, lockoutOnFailure: true);
        if (result.Succeeded)
        {
            _logger.LogInformation("Connexion réussie pour {UserIdMasked}", Mask(user.Id));
            if (user.MustChangePassword)
                return RedirectToAction(nameof(ChangePasswordObligatoire));

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Dashboard", "Home");
        }

        if (result.IsLockedOut)
        {
            ModelState.AddModelError(string.Empty, "Compte verrouillé.");
            return View(vm);
        }

        ModelState.AddModelError(string.Empty, "Identifiants invalides.");
        return View(vm);
    }

    [Authorize]
    [HttpGet]
    public IActionResult ChangePasswordObligatoire()
    {
        return View(new ForceChangePasswordVm());
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePasswordObligatoire(ForceChangePasswordVm vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        if (vm.OldPassword == vm.NewPassword)
        {
            ModelState.AddModelError(nameof(vm.NewPassword), "Le nouveau mot de passe doit être différent du mot de passe temporaire.");
            return View(vm);
        }

        var result = await _userManager.ChangePasswordAsync(user, vm.OldPassword, vm.NewPassword);
        if (!result.Succeeded)
        {
            foreach (var e in result.Errors)
                ModelState.AddModelError(string.Empty, e.Description);
            return View(vm);
        }

        user.MustChangePassword = false;
        await _userManager.UpdateAsync(user);
        await _userManager.UpdateSecurityStampAsync(user);
        await _signInManager.RefreshSignInAsync(user);

        TempData["Success"] = "Mot de passe modifié avec succès.";
        return RedirectToAction("Dashboard", "Home");
    }

    [Authorize]
    [HttpGet]
    public IActionResult ChangePassword()
    {
        return View(new ForceChangePasswordVm());
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ForceChangePasswordVm vm)
    {
        if (!ModelState.IsValid) return View(vm);
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        if (vm.OldPassword == vm.NewPassword)
        {
            ModelState.AddModelError(nameof(vm.NewPassword), "Le nouveau mot de passe doit être différent de l'ancien.");
            return View(vm);
        }

        var result = await _userManager.ChangePasswordAsync(user, vm.OldPassword, vm.NewPassword);
        if (!result.Succeeded)
        {
            foreach (var e in result.Errors)
                ModelState.AddModelError(string.Empty, e.Description);
            return View(vm);
        }

        user.MustChangePassword = false;
        await _userManager.UpdateAsync(user);
        await _userManager.UpdateSecurityStampAsync(user);
        await _signInManager.RefreshSignInAsync(user);
        TempData["Success"] = "Mot de passe modifié.";
        return RedirectToAction("Dashboard", "Home");
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult AccessDenied() => View();

    private static string Mask(string id) => id.Length <= 6 ? "***" : id[..3] + "***" + id[^2..];
}
