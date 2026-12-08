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

         // GET: Inscriptions/Import?classeId=5
public async Task<IActionResult> Import(int classeId)
{
    var classe = await _context.Classes.Include(c => c.Niveau).FirstOrDefaultAsync(c => c.Id == classeId);
    if (classe == null) return NotFound();

    var anneeActive = await _context.AnneesAcademiques.FirstOrDefaultAsync(a => a.EstActive);
    if (anneeActive == null)
    {
        TempData["Error"] = "Veuillez activer une année académique.";
        return RedirectToAction("Index", "AnneesAcademiques");
    }

    ViewBag.Classe = classe;
    ViewBag.Annee = anneeActive;
    return View();
}

// POST: Inscriptions/Import
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Import(int classeId, IFormFile fichier)
{
    var classe = await _context.Classes.Include(c => c.Niveau).FirstOrDefaultAsync(c => c.Id == classeId);
    var anneeActive = await _context.AnneesAcademiques.FirstOrDefaultAsync(a => a.EstActive);

    if (classe == null || anneeActive == null) return NotFound();

    if (fichier == null || fichier.Length == 0)
    {
        ModelState.AddModelError("", "Veuillez sélectionner un fichier CSV.");
        ViewBag.Classe = classe;
        ViewBag.Annee = anneeActive;
        return View();
    }

    var erreurs = new List<string>();
    var etudiantsImportes = new List<Etudiant>();

    // 1. Lecture du fichier
    using (var reader = new StreamReader(fichier.OpenReadStream()))
    {
        // On saute la première ligne (les en-têtes)
        var header = await reader.ReadLineAsync(); 
        
        int ligne = 2;
        while (!reader.EndOfStream)
        {
            var line = await reader.ReadLineAsync();
            if (string.IsNullOrWhiteSpace(line)) continue;

            var values = line.Split(',');
            
            // Vérification des champs obligatoires
            if (values.Length < 3)
            {
                erreurs.Add($"Ligne {ligne} : Format invalide (il faut 3 colonnes : Matricule, Nom, Prenom).");
                ligne++;
                continue;
            }

            string matricule = values[0].Trim();
            string nom = values[1].Trim();
            string prenom = values[2].Trim();

            if (string.IsNullOrEmpty(matricule) || string.IsNullOrEmpty(nom))
            {
                erreurs.Add($"Ligne {ligne} : Le matricule et le nom sont obligatoires.");
                ligne++;
                continue;
            }

            etudiantsImportes.Add(new Etudiant { Matricule = matricule, Nom = nom, Prenom = prenom });
            ligne++;
        }
    }

    // 2. Traitement des données
    if (erreurs.Count == 0)
    {
        foreach (var etudiantImporte in etudiantsImportes)
        {
            // RG06.2 : Vérifier si l'étudiant existe déjà par son matricule
            var etudiantExistant = await _context.Etudiants.FirstOrDefaultAsync(e => e.Matricule == etudiantImporte.Matricule);
            
            Etudiant etudiantFinal;

            if (etudiantExistant != null)
            {
                etudiantFinal = etudiantExistant; // RG06.2 : On le réutilise
            }
            else
            {
                // RG06.3 : Nouveau matricule, on le crée
                _context.Etudiants.Add(etudiantImporte);
                etudiantFinal = etudiantImporte;
            }

            // Vérifier s'il est déjà inscrit dans cette classe pour cette année (RG06.5)
            bool dejaInscrit = await _context.Inscriptions.AnyAsync(i => 
                i.Etudiant.Matricule == etudiantFinal.Matricule && 
                i.ClasseId == classeId && 
                i.AnneeAcademiqueId == anneeActive.Id);

            if (!dejaInscrit)
            {
                // Créer l'inscription
                var inscription = new Inscription
                {
                    Etudiant = etudiantFinal,
                    ClasseId = classeId,
                    AnneeAcademiqueId = anneeActive.Id,
                    DateInscription = DateTime.UtcNow
                };
                _context.Inscriptions.Add(inscription);
            }
        }

        await _context.SaveChangesAsync();
        TempData["Success"] = $"{etudiantsImportes.Count} étudiants traités avec succès.";
        return RedirectToAction(nameof(Index), new { classeId = classeId });
    }

    // S'il y a des erreurs, on les affiche (RG06.4)
    ViewBag.Erreurs = erreurs;
    ViewBag.Classe = classe;
    ViewBag.Annee = anneeActive;
    return View();
}
    }
}
}