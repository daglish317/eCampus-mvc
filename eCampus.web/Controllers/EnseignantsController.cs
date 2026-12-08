using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using eCampus.web.Data;
using eCampus.web.Models;
using eCampus.web.Models.EAcademie;
using Microsoft.AspNetCore.Authorization;
using eCampus.web.Common;

namespace eCampus.web.Controllers
{
    [Authorize(Roles = Roles.ResponsablePedagogique)]

namespace eCampus.web.Controllers
{
    [Authorize(Roles = "RespPedago")]
    public class EnseignantsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public EnseignantsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            // On pourrait lister les enseignants ici
            return View();
        }

        // GET: Enseignants/Create
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string email, string nom, string prenom, string password)
        {
            if (ModelState.IsValid)
            {
                // 1. Créer le compte utilisateur
                var user = new ApplicationUser { UserName = email, Email = email, Nom = nom, Prenom = prenom, EmailConfirmed = true };
                var result = await _userManager.CreateAsync(user, password);

                if (result.Succeeded)
                {
                    // Ajouter au rôle Enseignant (si tu as configuré les rôles)
                    await _userManager.AddToRoleAsync(user, "Enseignant");

                    // 2. Créer le profil Enseignant lié
                    var enseignant = new Enseignant { ApplicationUserId = user.Id };
                    _context.Enseignants.Add(enseignant);
                    await _context.SaveChangesAsync();

                    return RedirectToAction("Index", "Home"); // Redirection temporaire
                }
                
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }
            return View();
        }
    }
}
}