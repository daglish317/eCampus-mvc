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

namespace eCampus.web.Controllers
{
    [Authorize(Roles = "RespPedago")]
    public class ProgrammesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProgrammesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Programmes/Index/5 (5 = MatiereId)
        public async Task<IActionResult> Index(int matiereId)
        {
            var matiere = await _context.Matieres.FindAsync(matiereId);
            if (matiere == null) return NotFound();

            ViewBag.Matiere = matiere;

            var programmes = await _context.Programmes
                .Include(p => p.Niveau)
                .Include(p => p.Semestre)
                .Include(p => p.AnneeAcademique)
                .Where(p => p.MatiereId == matiereId)
                .ToListAsync();

            return View(programmes);
        }

        // GET: Programmes/Create?matiereId=5
        public async Task<IActionResult> Create(int matiereId)
        {
            var matiere = await _context.Matieres.FindAsync(matiereId);
            if (matiere == null) return NotFound();

            ViewBag.Matiere = matiere;
            
            // On ne peut associer qu'à l'année active (par souci de simplicité pour l'instant)
            var anneeActive = await _context.AnneesAcademiques.FirstOrDefaultAsync(a => a.EstActive);
            if (anneeActive == null)
            {
                TempData["Error"] = "Veuillez activer une année académique.";
                return RedirectToAction("Index", "AnneesAcademiques");
            }

            ViewBag.AnneeAcademiqueId = anneeActive.Id;
            ViewBag.NiveauId = new SelectList(await _context.Niveaux.ToListAsync(), "Id", "Libelle");
            ViewBag.SemestreId = new SelectList(await _context.Semestres.Where(s => s.AnneeAcademiqueId == anneeActive.Id).ToListAsync(), "Id", "Libelle");

            return View(new Programme { MatiereId = matiereId, AnneeAcademiqueId = anneeActive.Id });
        }

        // POST: Programmes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MatiereId,NiveauId,SemestreId,AnneeAcademiqueId")] Programme programme)
        {
            // Vérifier si le programme existe déjà (même matière, même niveau, même année, même semestre)
            bool existeDeja = await _context.Programmes.AnyAsync(p => 
                p.MatiereId == programme.MatiereId &&
                p.NiveauId == programme.NiveauId &&
                p.SemestreId == programme.SemestreId &&
                p.AnneeAcademiqueId == programme.AnneeAcademiqueId &&
                p.EstActif == true);

            if (existeDeja)
            {
                ModelState.AddModelError("", "Ce programme existe déjà pour ce niveau et ce semestre.");
            }

            if (ModelState.IsValid)
            {
                programme.DateEffet = System.DateTime.UtcNow;
                programme.EstActif = true;
                _context.Add(programme);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index), new { matiereId = programme.MatiereId });
            }

            // Si erreur, on recharge les listes
            var matiere = await _context.Matieres.FindAsync(programme.MatiereId);
            ViewBag.Matiere = matiere;
            ViewBag.AnneeAcademiqueId = programme.AnneeAcademiqueId;
            ViewBag.NiveauId = new SelectList(await _context.Niveaux.ToListAsync(), "Id", "Libelle", programme.NiveauId);
            ViewBag.SemestreId = new SelectList(await _context.Semestres.Where(s => s.AnneeAcademiqueId == programme.AnneeAcademiqueId).ToListAsync(), "Id", "Libelle", programme.SemestreId);
            
            return View(programme);
        }
    }
}
}