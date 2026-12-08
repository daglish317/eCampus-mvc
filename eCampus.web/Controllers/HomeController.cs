using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using eCampus.web.Models.EAcademie;
using eCampus.web.Models;


namespace eCampus.web.Controllers;

public class HomeController : Controller
{
        public IActionResult Index()
    {
        // Un utilisateur connecté arrive directement sur son espace
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Dashboard", new { area = "" });

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
    
}

