using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using eCampus.web.Data;
using eCampus.web.Models.EAcademie;
using Microsoft.AspNetCore.Authorization;
using eCampus.web.Common;

namespace eCampus.web.Controllers
{
    [Authorize(Roles = Roles.ResponsablePedagogique)]

namespace eCampus.web.Controllers
{
    [Authorize(Roles = "RespPedago")]
    public class SemestresController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SemestresController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Semestres/Index/5 (5 = AnneeAcademiqueId)
        public async Task<IActionResult> Index(int anneeId)
        {
            var annee = await _context.AnneesAcademiques.FindAsync(anneeId);
            if (annee == null) return NotFound();

            ViewBag.Annee = annee;
            var semestres = await _context.Semestres
                .Where(s => s.AnneeAcademiqueId == anneeId)
                .OrderBy(s => s.DateDebut)
                .ToListAsync();
            
            return View(semestres);
        }

        // GET: Semestres/Create?anneeId=5
        public async Task<IActionResult> Create(int anneeId)
        {
            var annee = await _context.AnneesAcademiques.FindAsync(anneeId);
            if (annee == null) return NotFound();

            ViewBag.Annee = annee;
            return View(new Semestre { AnneeAcademiqueId = anneeId });
        }

        // POST: Semestres/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Semestre semestre)
        {
            var annee = await _context.AnneesAcademiques.FindAsync(semestre.AnneeAcademiqueId);
            if (annee == null) return NotFound();

            // RG01.3 : Vérifier la cohérence des dates avec l'année parente
            if (semestre.DateDebut < annee.DateDebut || semestre.DateFin > annee.DateFin)
            {
                ModelState.AddModelError("", "Les dates du semestre doivent être comprises dans les dates de l'année académique.");
            }
            if (semestre.DateFin <= semestre.DateDebut)
            {
                ModelState.AddModelError("DateFin", "La date de fin doit être après la date de début.");
            }

            if (ModelState.IsValid)
            {
                _context.Add(semestre);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index), new { anneeId = semestre.AnneeAcademiqueId });
            }

            ViewBag.Annee = annee;
            return View(semestre);
        }
    }
}
}