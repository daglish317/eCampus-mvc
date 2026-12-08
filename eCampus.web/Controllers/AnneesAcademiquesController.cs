using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using eCampus.web.Data;
using eCampus.web.Models.EAcademie;
using Microsoft.AspNetCore.Authorization;
using eCampus.web.Common;
// Si tu as mis tes modèles dans EAcademie, ajoute : using eCampus.web.Models.EAcademie;

namespace eCampus.web.Controllers
{   
    [Authorize(Roles = Roles.ResponsablePedagogique)]
using Microsoft.AspNetCore.Authorization; 

namespace eCampus.web.Controllers
{
    [Authorize(Roles = "RespPedago")]
    public class AnneesAcademiquesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AnneesAcademiquesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Liste des années
        public async Task<IActionResult> Index()
        {
            var annees = await _context.AnneesAcademiques
                .OrderByDescending(a => a.DateDebut)
                .ToListAsync();
            return View(annees);
        }

        // GET: Créer une année
        public IActionResult Create()
        {
            return View();
        }

        // POST: Créer une année
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AnneeAcademique annee)
        {
            // RG01.3 : Vérifier la cohérence des dates
            if (annee.DateFin <= annee.DateDebut)
            {
                ModelState.AddModelError("DateFin", "La date de fin doit être après la date de début.");
            }

            if (ModelState.IsValid)
            {
                _context.Add(annee);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(annee);
        }

        // POST: Activer une année (RG01.1)
        [HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Activer(int id)
{
    // On démarre une transaction
    using var transaction = await _context.Database.BeginTransactionAsync();

    try
    {
        // 1. Désactiver toutes les autres années
        var toutes = await _context.AnneesAcademiques.ToListAsync();
        foreach (var a in toutes)
        {
            a.EstActive = false;
        }
        
        // On sauvegarde la désactivation AVANT d'activer la nouvelle
        await _context.SaveChangesAsync();

        // 2. Activer l'année choisie
        var anneeActive = await _context.AnneesAcademiques.FindAsync(id);
        if (anneeActive != null)
        {
            anneeActive.EstActive = true;
            await _context.SaveChangesAsync();
        }

        // Si tout s'est bien passé, on valide la transaction
        await transaction.CommitAsync();
    }
    catch (Exception)
    {
        // En cas d'erreur, on annule tout
        await transaction.RollbackAsync();
        throw; 
    }

    return RedirectToAction(nameof(Index));
}
    }
}
}