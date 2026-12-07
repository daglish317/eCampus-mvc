using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using eCampus.web.Data;
using eCampus.web.Models.EAcademie;
using Microsoft.AspNetCore.Authorization;

namespace eCampus.web.Controllers
{
    [Authorize(Roles = "RespPedago")]
    public class ProgrammesHebdomadairesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProgrammesHebdomadairesController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // GET: ProgrammesHebdomadaires
        public async Task<IActionResult> Index()
        {
            var programmes = await _context.ProgrammesHebdomadaires
                .Include(p => p.AnneeAcademique)
                .Include(p => p.Niveau)
                .OrderByDescending(p => p.DateImport)
                .ToListAsync();
            return View(programmes);
        }

        // GET: ProgrammesHebdomadaires/Create
        public async Task<IActionResult> Create()
        {
            var anneeActive = await _context.AnneesAcademiques.FirstOrDefaultAsync(a => a.EstActive);
            if (anneeActive == null)
            {
                TempData["Error"] = "Veuillez activer une année académique avant d'importer un programme.";
                return RedirectToAction("Index", "AnneesAcademiques");
            }

            ViewBag.AnneeAcademiqueId = anneeActive.Id;
            ViewBag.NiveauId = new SelectList(await _context.Niveaux.ToListAsync(), "Id", "Libelle");
            return View();
        }

        // POST: ProgrammesHebdomadaires/Create (Upload du fichier)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int anneeAcademiqueId, int niveauId, IFormFile fichier)
        {
            if (fichier == null || fichier.Length == 0)
            {
                ModelState.AddModelError("fichier", "Veuillez sélectionner un fichier.");
            }

            if (ModelState.IsValid)
            {
                // Sauvegarde du fichier sur le serveur
                string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "programmes");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                string uniqueFileName = Guid.NewGuid().ToString() + "_" + fichier.FileName;
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await fichier.CopyToAsync(fileStream);
                }

                // Création de l'enregistrement
                var programmeHebdo = new ProgrammeHebdomadaire
                {
                    AnneeAcademiqueId = anneeAcademiqueId,
                    NiveauId = niveauId,
                    CheminFichier = "/uploads/programmes/" + uniqueFileName,
                    DateImport = DateTime.UtcNow,
                    EstPubliee = false // RG05.5 : Non publié par défaut
                };

                _context.Add(programmeHebdo);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // Recharger les listes en cas d'erreur
            ViewBag.AnneeAcademiqueId = anneeAcademiqueId;
            ViewBag.NiveauId = new SelectList(await _context.Niveaux.ToListAsync(), "Id", "Libelle", niveauId);
            return View();
        }

        // POST: ProgrammesHebdomadaires/Publier/5
        [HttpPost]
        public async Task<IActionResult> Publier(int id)
        {
            var prog = await _context.ProgrammesHebdomadaires.FindAsync(id);
            if (prog != null)
            {
                prog.EstPubliee = true; // RG05.5 : Publication
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}