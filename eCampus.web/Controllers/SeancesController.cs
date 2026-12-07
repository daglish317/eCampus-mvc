using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using eCampus.web.Data;
using eCampus.web.Models.EAcademie;
using Microsoft.AspNetCore.Authorization;

namespace eCampus.web.Controllers
{
    [Authorize(Roles = "RespPedago")]
    public class SeancesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SeancesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Seances/Index/5 (5 = ProgrammeHebdoId)
        public async Task<IActionResult> Index(int programmeHebdoId)
        {
            var programmeHebdo = await _context.ProgrammesHebdomadaires
                .Include(p => p.Niveau)
                .FirstOrDefaultAsync(p => p.Id == programmeHebdoId);

            if (programmeHebdo == null) return NotFound();

            ViewBag.ProgrammeHebdo = programmeHebdo;

            var seances = await _context.Seances
            .Include(s => s.Programme).ThenInclude(p => p.Matiere)
            .Include(s => s.Enseignant).ThenInclude(e => e.ApplicationUser)
            .Where(s => s.ProgrammeHebdomadaireId == programmeHebdoId)
            .OrderBy(s => s.Date) // ✅ On trie par date en base
            .ToListAsync();

        // ✅ On trie par heure en mémoire (côté client)
        seances = seances.OrderBy(s => s.HeureDebut).ToList();

            return View(seances);
        }

        // GET: Seances/Create?programmeHebdoId=5
        public async Task<IActionResult> Create(int programmeHebdoId)
        {
            var programmeHebdo = await _context.ProgrammesHebdomadaires
                .Include(p => p.Niveau)
                .FirstOrDefaultAsync(p => p.Id == programmeHebdoId);

            if (programmeHebdo == null) return NotFound();
            if (programmeHebdo.EstPubliee) return BadRequest("Impossible de modifier un programme publié (RG05.5).");

            ViewBag.ProgrammeHebdo = programmeHebdo;

            // On ne propose que les programmes académiques liés à ce niveau et à l'année
            var programmesAcademiques = await _context.Programmes
                .Include(p => p.Matiere)
                .Where(p => p.NiveauId == programmeHebdo.NiveauId && p.AnneeAcademiqueId == programmeHebdo.AnneeAcademiqueId && p.EstActif)
                .ToListAsync();

            ViewBag.ProgrammeId = new SelectList(programmesAcademiques.Select(p => new { 
                Id = p.Id, 
                NomAffiche = p.Matiere != null ? p.Matiere.Libelle : "Inconnue" 
            }), "Id", "NomAffiche");

            // Liste des enseignants
            var enseignants = await _context.Enseignants.Include(e => e.ApplicationUser).ToListAsync();
            ViewBag.EnseignantId = new SelectList(enseignants.Select(e => new { 
                Id = e.Id, 
                NomComplet = $"{e.ApplicationUser?.Nom} {e.ApplicationUser?.Prenom}" 
            }), "Id", "NomComplet");

            return View(new Seance { ProgrammeHebdomadaireId = programmeHebdoId });
        }

        // POST: Seances/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ProgrammeHebdomadaireId,ProgrammeId,EnseignantId,Date,HeureDebut,Duree,Salle")] Seance seance)
        {
            var programmeHebdo = await _context.ProgrammesHebdomadaires.FindAsync(seance.ProgrammeHebdomadaireId);
            if (programmeHebdo == null) return NotFound();
            if (programmeHebdo.EstPubliee) return BadRequest("Programme publié, modification impossible.");

            if (ModelState.IsValid)
            {
                seance.EstPubliee = false; // La séance est prête mais pas encore publiée
                _context.Add(seance);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index), new { programmeHebdoId = seance.ProgrammeHebdomadaireId });
            }

            // En cas d'erreur, on recharge les listes
            ViewBag.ProgrammeHebdo = programmeHebdo;
            var programmesAcademiques = await _context.Programmes.Include(p => p.Matiere)
                .Where(p => p.NiveauId == programmeHebdo.NiveauId && p.AnneeAcademiqueId == programmeHebdo.AnneeAcademiqueId && p.EstActif).ToListAsync();
            ViewBag.ProgrammeId = new SelectList(programmesAcademiques.Select(p => new { Id = p.Id, NomAffiche = p.Matiere?.Libelle }), "Id", "NomAffiche", seance.ProgrammeId);
            
            var enseignants = await _context.Enseignants.Include(e => e.ApplicationUser).ToListAsync();
            ViewBag.EnseignantId = new SelectList(enseignants.Select(e => new { Id = e.Id, NomComplet = $"{e.ApplicationUser?.Nom} {e.ApplicationUser?.Prenom}" }), "Id", "NomComplet", seance.EnseignantId);

            return View(seance);
        }
    }
}