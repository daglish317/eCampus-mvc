using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using eCampus.web.Data;
using eCampus.web.Models.EAcademie;
using Microsoft.AspNetCore.Authorization;
using eCampus.web.Common;

namespace eCampus.web.Controllers
{
    [Authorize(Roles = Roles.ResponsablePedagogique)]
    public class InscriptionsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public InscriptionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Inscriptions/Index/5 (5 = ClasseId)
        public async Task<IActionResult> Index(int classeId)
        {
            var classe = await _context.Classes
                .Include(c => c.Niveau)
                .FirstOrDefaultAsync(c => c.Id == classeId);
            
            if (classe == null) return NotFound();

            // Trouver l'année active
            var anneeActive = await _context.AnneesAcademiques.FirstOrDefaultAsync(a => a.EstActive);
            if (anneeActive == null)
            {
                TempData["Error"] = "Veuillez activer une année académique avant de gérer les inscriptions.";
                return RedirectToAction("Index", "AnneesAcademiques");
            }

            ViewBag.Classe = classe;
            ViewBag.Annee = anneeActive;

            // Récupérer les inscriptions pour cette classe et cette année
            var inscriptions = await _context.Inscriptions
                .Include(i => i.Etudiant)
                .Where(i => i.ClasseId == classeId && i.AnneeAcademiqueId == anneeActive.Id)
                .ToListAsync();

            return View(inscriptions);
        }

        // GET: Inscriptions/Create?classeId=5
        public async Task<IActionResult> Create(int classeId)
        {
            var classe = await _context.Classes.Include(c => c.Niveau).FirstOrDefaultAsync(c => c.Id == classeId);
            if (classe == null) return NotFound();

            var anneeActive = await _context.AnneesAcademiques.FirstOrDefaultAsync(a => a.EstActive);
            if (anneeActive == null) return RedirectToAction("Index", "AnneesAcademiques");

            ViewBag.Classe = classe;
            ViewBag.Annee = anneeActive;

            // Liste des étudiants qui ne sont pas encore inscrits dans cette classe cette année
            var etudiantsInscritsIds = await _context.Inscriptions
                .Where(i => i.ClasseId == classeId && i.AnneeAcademiqueId == anneeActive.Id)
                .Select(i => i.EtudiantId)
                .ToListAsync();

            var etudiantsDisponibles = await _context.Etudiants
                .Where(e => !etudiantsInscritsIds.Contains(e.Id))
                .ToListAsync();

            ViewBag.EtudiantId = new SelectList(etudiantsDisponibles, "Id", "Nom");
            return View(new Inscription { ClasseId = classeId, AnneeAcademiqueId = anneeActive.Id });
        }

        // POST: Inscriptions/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EtudiantId,ClasseId,AnneeAcademiqueId")] Inscription inscription)
        {
            if (ModelState.IsValid)
            {
                inscription.DateInscription = System.DateTime.UtcNow;
                _context.Add(inscription);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index), new { classeId = inscription.ClasseId });
            }
            
            // En cas d'erreur, recharger les ViewBags...
            return RedirectToAction(nameof(Index), new { classeId = inscription.ClasseId });
        }
    }
}