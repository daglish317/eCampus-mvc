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
    public class ClassesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ClassesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Classes/Index/5 (5 = NiveauId)
        public async Task<IActionResult> Index(int niveauId)
        {
            var niveau = await _context.Niveaux.FindAsync(niveauId);
            if (niveau == null) return NotFound();

            ViewBag.Niveau = niveau;
            var classes = await _context.Classes
                .Where(c => c.NiveauId == niveauId)
                .ToListAsync();
            return View(classes);
        }

        // GET: Classes/Create?niveauId=5
        public async Task<IActionResult> Create(int niveauId)
        {
            var niveau = await _context.Niveaux.FindAsync(niveauId);
            if (niveau == null) return NotFound();

            ViewBag.Niveau = niveau;
            return View(new Classe { NiveauId = niveauId });
        }

        // POST: Classes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Libelle,NiveauId")] Classe classe)
        {
            if (ModelState.IsValid)
            {
                _context.Add(classe);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index), new { niveauId = classe.NiveauId });
            }
            ViewBag.Niveau = await _context.Niveaux.FindAsync(classe.NiveauId);
            return View(classe);
        }
    }
}
}