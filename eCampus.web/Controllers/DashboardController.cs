using eCampus.web.Common;
using eCampus.web.Models.EAcademie;
using eCampus.web.Models.ETextBook;
using eCampus.web.Services.Admin;
using eCampus.web.Services.ETextBook;
using eCampus.web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace eCampus.web.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly CompteService _comptes;
    private readonly ConsultationCahierService _consultation;
    private readonly UserManager<ApplicationUser> _userManager;

    public DashboardController(
        CompteService comptes,
        ConsultationCahierService consultation,
        UserManager<ApplicationUser> userManager)
    {
        _comptes = comptes;
        _consultation = consultation;
        _userManager = userManager;
    }

    // GET: /Dashboard — aiguille vers l'espace du rôle
    public IActionResult Index()
    {
        if (User.IsInRole(Roles.AdministrateurSysteme))
            return RedirectToAction(nameof(Admin));

        if (User.IsInRole(Roles.ResponsablePedagogique))
            return RedirectToAction(nameof(Responsable));

        if (User.IsInRole(Roles.Enseignant))
            return RedirectToAction(nameof(Enseignant));

        if (User.IsInRole(Roles.Etudiant))
            return RedirectToAction(nameof(Etudiant));

        return View("AucunRole");
    }

    [Authorize(Roles = Roles.AdministrateurSysteme)]
    public async Task<IActionResult> Admin()
    {
        var comptes = await _comptes.ListerComptesAsync();

        return View(new DashboardAdminViewModel
        {
            TotalComptes = comptes.Count,
            ComptesActifs = comptes.Count(c => !c.EstVerrouille),
            ComptesDesactives = comptes.Count(c => c.EstVerrouille),
            Enseignants = comptes.Count(c => c.Roles.Contains(Roles.Enseignant)),
            Responsables = comptes.Count(c => c.Roles.Contains(Roles.ResponsablePedagogique)),
            Administrateurs = comptes.Count(c => c.Roles.Contains(Roles.AdministrateurSysteme)),
            Etudiants = comptes.Count(c => c.Roles.Contains(Roles.Etudiant))
        });
    }

    [Authorize(Roles = Roles.ResponsablePedagogique)]
    public async Task<IActionResult> Responsable()
    {
        var file = await _consultation.ListerEntreesEnAttenteAsync();
        var programmes = await _consultation.ListerProgrammesAsync();

        return View(new DashboardResponsableViewModel
        {
            EntreesEnAttente = file.Count,
            NombreProgrammes = programmes.Count,
            FileAttente = file.Take(5).ToList()
        });
    }

    [Authorize(Roles = Roles.Enseignant)]
    public async Task<IActionResult> Enseignant()
    {
        var seances = await _consultation.ListerSeancesEnseignantAsync(_userManager.GetUserId(User)!);

        return View(new DashboardEnseignantViewModel
        {
            TotalSeances = seances.Count,
            NonRemplies = seances.Count(s => s.Statut == StatutCahier.NonRempli),
            EnPreparation = seances.Count(s => s.Statut == StatutCahier.EnPreparation),
            Retournees = seances.Count(s => s.Statut == StatutCahier.Retourne),
            EnAttente = seances.Count(s => s.Statut == StatutCahier.EnAttente),
            Validees = seances.Count(s => s.Statut == StatutCahier.Valide),
            ARemplir = seances
                .Where(s => s.Statut is StatutCahier.NonRempli or StatutCahier.EnPreparation or StatutCahier.Retourne)
                .Take(5)
                .ToList()
        });
    }

    [Authorize(Roles = Roles.Etudiant)]
    public async Task<IActionResult> Etudiant()
    {
        var cahiers = await _consultation.ListerCahiersEtudiantAsync(_userManager.GetUserId(User)!);

        return View(new DashboardEtudiantViewModel
        {
            NombreCahiers = cahiers.Count,
            DerniersCahiers = cahiers.TakeLast(5).Reverse().ToList()
        });
    }
}