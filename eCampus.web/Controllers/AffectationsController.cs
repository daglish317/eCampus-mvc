using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using eCampus.web.Common;
using eCampus.web.Data;
using eCampus.web.Models.EAcademie;
using eCampus.web.Models;
using Microsoft.AspNetCore.Authorization;

namespace eCampus.web.Controllers
{
   
    // Sans cette protection, n'importe qui pouvait modifier les droits des enseignants.
        // La gestion des affectations relève du responsable pédagogique
    [Authorize(Roles = Roles.ResponsablePedagogique)]
    [Authorize(Roles = "RespPedago")]
    public class AffectationsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AffectationsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Affectations/Index/5 (5 = ProgrammeId)
        public async Task<IActionResult> Index(int programmeId)
        {
            var programme = await _context.Programmes
                .Include(p => p.Matiere)
                .Include(p => p.Niveau)
                .Include(p => p.Semestre)
                .FirstOrDefaultAsync(p => p.Id == programmeId);

            if (programme == null) return NotFound();

            ViewBag.Programme = programme;

            var affectations = await _context.Affectations
                .Include(a => a.Enseignant)
                    .ThenInclude(e => e.ApplicationUser) // Pour récupérer le nom
                .Where(a => a.ProgrammeId == programmeId)
                .OrderByDescending(a => a.DateDebut)
                .ToListAsync();

            return View(affectations);
        }

        // GET: Affectations/Create?programmeId=5
        public async Task<IActionResult> Create(int programmeId)
        {
            var programme = await _context.Programmes
                .Include(p => p.Matiere)
                .Include(p => p.Niveau)
                .FirstOrDefaultAsync(p => p.Id == programmeId);

            if (programme == null) return NotFound();

            ViewBag.Programme = programme;

            // Liste des enseignants existants
            var enseignants = await _context.Enseignants
                .Include(e => e.ApplicationUser)
                .ToListAsync();

            // On crée une liste déroulante. Si l'utilisateur n'a pas de Nom, on affiche l'email.
            var listeEnseignants = enseignants.Select(e => new {
                Id = e.Id,
                NomComplet = e.ApplicationUser != null ? $"{e.ApplicationUser.Nom} {e.ApplicationUser.Prenom}" : "Enseignant inconnu"
            });

            ViewBag.EnseignantId = new SelectList(listeEnseignants, "Id", "NomComplet");

            return View(new Affectation { ProgrammeId = programmeId });
        }

        // POST: Affectations/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EnseignantId,ProgrammeId,DateDebut")] Affectation affectation)
        {
            // Vérifier si l'enseignant a déjà une affectation active sur ce programme
            bool dejaAffecte = await _context.Affectations.AnyAsync(a =>
                a.ProgrammeId == affectation.ProgrammeId &&
                a.EnseignantId == affectation.EnseignantId &&
                a.DateFin == null);

            if (dejaAffecte)
            {
                ModelState.AddModelError("", "Cet enseignant est déjà affecté à ce programme.");
            }

            if (ModelState.IsValid)
            {
                _context.Add(affectation);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index), new { programmeId = affectation.ProgrammeId });
            }

            // Recharger les données en cas d'erreur
            var programme = await _context.Programmes.Include(p => p.Matiere).Include(p => p.Niveau).FirstOrDefaultAsync(p => p.Id == affectation.ProgrammeId);
            ViewBag.Programme = programme;
            var enseignants = await _context.Enseignants.Include(e => e.ApplicationUser).ToListAsync();
            var listeEnseignants = enseignants.Select(e => new { Id = e.Id, NomComplet = $"{e.ApplicationUser?.Nom} {e.ApplicationUser?.Prenom}" });
            ViewBag.EnseignantId = new SelectList(listeEnseignants, "Id", "NomComplet", affectation.EnseignantId);

            return View(affectation);
        }

        // POST: Affectations/Terminer/5 (Pour retirer un enseignant)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Terminer(int id)
        {
            var affectation = await _context.Affectations.FindAsync(id);
            if (affectation != null)
            {
                affectation.DateFin = DateTime.UtcNow; // On ne supprime pas, on met une date de fin (RG04.5)
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index), new { programmeId = affectation.ProgrammeId });
            }
            return NotFound();
        }
    }
}