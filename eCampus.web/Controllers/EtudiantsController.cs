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
    public class EtudiantsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EtudiantsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Etudiants
        public async Task<IActionResult> Index()
        {
            return View(await _context.Etudiants.ToListAsync());
        }

        // GET: Etudiants/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Etudiants/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Matricule,Nom,Prenom")] Etudiant etudiant)
        {
            // RG06.1 : Vérifier l'unicité du matricule
            if (await _context.Etudiants.AnyAsync(e => e.Matricule == etudiant.Matricule))
            {
                ModelState.AddModelError("Matricule", "Ce matricule existe déjà.");
            }

            if (ModelState.IsValid)
            {
                _context.Add(etudiant);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(etudiant);
        }

        // GET: Etudiants/Details/5
public async Task<IActionResult> Details(int? id)
{
    if (id == null) return NotFound();

    // On charge l'étudiant AVEC ses inscriptions, et pour chaque inscription, 
    // on charge la classe, le niveau et l'année académique.
    var etudiant = await _context.Etudiants
        .Include(e => e.Inscriptions)
            .ThenInclude(i => i.Classe)
                .ThenInclude(c => c.Niveau)
        .Include(e => e.Inscriptions)
            .ThenInclude(i => i.AnneeAcademique)
        .FirstOrDefaultAsync(m => m.Id == id);

    if (etudiant == null) return NotFound();

    return View(etudiant);
}
    }
}
}