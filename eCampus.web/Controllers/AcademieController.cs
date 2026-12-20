using System.Security.Claims;
using eCampus.web.Common;
using eCampus.web.Models;
using eCampus.web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eCampus.web.Controllers;

[Authorize(Roles = AppRoles.ResponsablePedagogique)]
public class AcademieController : Controller
{
    private readonly IAcademieService _svc;
    public AcademieController(IAcademieService svc) => _svc = svc;

    public IActionResult Index() => View();

    // =====================================================================
    // ANNÉES
    // =====================================================================
    public async Task<IActionResult> Annees() => View(await _svc.GetAnneesAsync());

    [HttpGet]
    public IActionResult CreateAnnee() => View(new AnneeAcademique
    {
        DateDebut = DateOnly.FromDateTime(DateTime.Today),
        DateFin = DateOnly.FromDateTime(DateTime.Today.AddYears(1))
    });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateAnnee(AnneeAcademique m)
    {
        if (!ModelState.IsValid) return View(m);
        var r = await _svc.CreateAnneeAsync(m);
        if (!r.Succeeded) { ModelState.AddModelError("", r.Error!); return View(m); }
        TempData["Success"] = "Année créée.";
        return RedirectToAction(nameof(Annees));
    }

    [HttpGet]
    public async Task<IActionResult> EditAnnee(int id)
    {
        var annee = await _svc.GetAnneeByIdAsync(id);
        if (annee == null) return NotFound();
        return View(annee);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditAnnee(int id, AnneeAcademique m)
    {
        if (id != m.Id) return NotFound();
        if (!ModelState.IsValid) return View(m);
        var r = await _svc.UpdateAnneeAsync(m);
        if (!r.Succeeded) { ModelState.AddModelError("", r.Error!); return View(m); }
        TempData["Success"] = "Année modifiée.";
        return RedirectToAction(nameof(Annees));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ActiverAnnee(int id)
    {
        var r = await _svc.SetAnneeActiveAsync(id);
        TempData[r.Succeeded ? "Success" : "Error"] = r.Succeeded ? "Année activée." : r.Error;
        return RedirectToAction(nameof(Annees));
    }

    // =====================================================================
    // NIVEAUX
    // =====================================================================
    public async Task<IActionResult> Niveaux() => View(await _svc.GetNiveauxAsync());

    [HttpGet]
    public IActionResult CreateNiveau() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateNiveau(string libelle)
    {
        var r = await _svc.CreateNiveauAsync(libelle);
        if (!r.Succeeded) { ModelState.AddModelError("", r.Error!); return View(); }
        TempData["Success"] = "Niveau créé.";
        return RedirectToAction(nameof(Niveaux));
    }

    [HttpGet]
    public async Task<IActionResult> EditNiveau(int id)
    {
        var niveau = await _svc.GetNiveauByIdAsync(id);
        if (niveau == null) return NotFound();
        return View(niveau);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditNiveau(int id, Niveau m)
    {
        if (id != m.Id) return NotFound();
        if (!ModelState.IsValid) return View(m);
        var r = await _svc.UpdateNiveauAsync(m);
        if (!r.Succeeded) { ModelState.AddModelError("", r.Error!); return View(m); }
        TempData["Success"] = "Niveau modifié.";
        return RedirectToAction(nameof(Niveaux));
    }

    // =====================================================================
    // CLASSES
    // =====================================================================
    public async Task<IActionResult> Classes()
    {
        ViewBag.Niveaux = await _svc.GetNiveauxAsync();
        return View(await _svc.GetClassesAsync());
    }

    [HttpGet]
    public async Task<IActionResult> CreateClasse()
    {
        ViewBag.Niveaux = await _svc.GetNiveauxAsync();
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateClasse(string libelle, int niveauId)
    {
        var r = await _svc.CreateClasseAsync(libelle, niveauId);
        if (!r.Succeeded)
        {
            ModelState.AddModelError("", r.Error!);
            ViewBag.Niveaux = await _svc.GetNiveauxAsync();
            return View();
        }
        TempData["Success"] = "Classe créée.";
        return RedirectToAction(nameof(Classes));
    }

    [HttpGet]
    public async Task<IActionResult> EditClasse(int id)
    {
        var classe = await _svc.GetClasseByIdAsync(id);
        if (classe == null) return NotFound();
        ViewBag.Niveaux = await _svc.GetNiveauxAsync();
        return View(classe);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditClasse(int id, Classe m)
    {
        if (id != m.Id) return NotFound();
        if (!ModelState.IsValid)
        {
            ViewBag.Niveaux = await _svc.GetNiveauxAsync();
            return View(m);
        }
        var r = await _svc.UpdateClasseAsync(m);
        if (!r.Succeeded)
        {
            ModelState.AddModelError("", r.Error!);
            ViewBag.Niveaux = await _svc.GetNiveauxAsync();
            return View(m);
        }
        TempData["Success"] = "Classe modifiée.";
        return RedirectToAction(nameof(Classes));
    }

    // =====================================================================
    // MATIÈRES
    // =====================================================================
    public async Task<IActionResult> Matieres() => View(await _svc.GetMatieresAsync());

    [HttpGet]
    public IActionResult CreateMatiere() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateMatiere(string code, string libelle)
    {
        var r = await _svc.CreateMatiereAsync(code, libelle);
        if (!r.Succeeded) { ModelState.AddModelError("", r.Error!); return View(); }
        TempData["Success"] = "Matière créée.";
        return RedirectToAction(nameof(Matieres));
    }

    [HttpGet]
    public async Task<IActionResult> EditMatiere(int id)
    {
        var matiere = await _svc.GetMatiereByIdAsync(id);
        if (matiere == null) return NotFound();
        return View(matiere);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditMatiere(int id, Matiere m)
    {
        if (id != m.Id) return NotFound();
        if (!ModelState.IsValid) return View(m);
        var r = await _svc.UpdateMatiereAsync(m);
        if (!r.Succeeded) { ModelState.AddModelError("", r.Error!); return View(m); }
        TempData["Success"] = "Matière modifiée.";
        return RedirectToAction(nameof(Matieres));
    }

    // =====================================================================
    // SEMESTRES
    // =====================================================================
    public async Task<IActionResult> Semestres(int? anneeId)
    {
        ViewBag.Annees = await _svc.GetAnneesAsync();
        return View(await _svc.GetSemestresAsync(anneeId));
    }

    [HttpGet]
    public async Task<IActionResult> CreateSemestre()
    {
        ViewBag.Annees = await _svc.GetAnneesAsync();
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateSemestre(string libelle, int anneeAcademiqueId)
    {
        var r = await _svc.CreateSemestreAsync(libelle, anneeAcademiqueId);
        if (!r.Succeeded)
        {
            ModelState.AddModelError("", r.Error!);
            ViewBag.Annees = await _svc.GetAnneesAsync();
            return View();
        }
        TempData["Success"] = "Semestre créé.";
        return RedirectToAction(nameof(Semestres));
    }

    [HttpGet]
    public async Task<IActionResult> EditSemestre(int id)
    {
        var semestre = await _svc.GetSemestreByIdAsync(id);
        if (semestre == null) return NotFound();
        ViewBag.Annees = await _svc.GetAnneesAsync();
        return View(semestre);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditSemestre(int id, Semestre m)
    {
        if (id != m.Id) return NotFound();
        if (!ModelState.IsValid)
        {
            ViewBag.Annees = await _svc.GetAnneesAsync();
            return View(m);
        }
        var r = await _svc.UpdateSemestreAsync(m);
        if (!r.Succeeded)
        {
            ModelState.AddModelError("", r.Error!);
            ViewBag.Annees = await _svc.GetAnneesAsync();
            return View(m);
        }
        TempData["Success"] = "Semestre modifié.";
        return RedirectToAction(nameof(Semestres));
    }

    // =====================================================================
    // PROGRAMMES
    // =====================================================================
    public async Task<IActionResult> Programmes(int? anneeId)
    {
        ViewBag.Annees = await _svc.GetAnneesAsync();
        ViewBag.Matieres = await _svc.GetMatieresAsync();
        ViewBag.Niveaux = await _svc.GetNiveauxAsync();
        ViewBag.Semestres = await _svc.GetSemestresAsync(anneeId);
        return View(await _svc.GetProgrammesAsync(anneeId));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateProgramme(int matiereId, int niveauId, int semestreId, int anneeId, string? code)
    {
        var r = await _svc.CreateProgrammeAsync(matiereId, niveauId, semestreId, anneeId, code);
        TempData[r.Succeeded ? "Success" : "Error"] = r.Succeeded ? "Programme créé." : r.Error;
        return RedirectToAction(nameof(Programmes), new { anneeId });
    }

    // =====================================================================
    // INSCRIPTIONS
    // =====================================================================
    public async Task<IActionResult> Inscriptions(int? anneeId)
    {
        ViewBag.Annees = await _svc.GetAnneesAsync();
        ViewBag.Classes = await _svc.GetClassesAsync();
        ViewBag.Etudiants = await _svc.GetEtudiantsAsync();
        return View(await _svc.GetInscriptionsAsync(anneeId));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Inscrire(int etudiantId, int classeId, int anneeId)
    {
        var r = await _svc.InscrireEtudiantAsync(etudiantId, classeId, anneeId);
        TempData[r.Succeeded ? "Success" : "Error"] = r.Succeeded ? "Étudiant inscrit." : r.Error;
        return RedirectToAction(nameof(Inscriptions), new { anneeId });
    }

    // =====================================================================
    // AFFECTATIONS
    // =====================================================================
    public async Task<IActionResult> Affectations(int? programmeId)
    {
        ViewBag.Programmes = await _svc.GetProgrammesAsync();
        ViewBag.Enseignants = await _svc.GetEnseignantsAsync();
        return View(await _svc.GetAffectationsAsync(programmeId));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Affecter(int enseignantId, int programmeId, DateOnly dateDebut)
    {
        var r = await _svc.AffecterEnseignantAsync(enseignantId, programmeId, dateDebut);
        TempData[r.Succeeded ? "Success" : "Error"] = r.Succeeded ? "Enseignant affecté." : r.Error;
        return RedirectToAction(nameof(Affectations), new { programmeId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CloturerAffectation(int id, DateOnly dateFin, int? programmeId)
    {
        var r = await _svc.CloturerAffectationAsync(id, dateFin);
        TempData[r.Succeeded ? "Success" : "Error"] = r.Succeeded ? "Affectation clôturée." : r.Error;
        return RedirectToAction(nameof(Affectations), new { programmeId });
    }

    // =====================================================================
    // PROGRAMMES HEBDO + SÉANCES
    // =====================================================================
    public async Task<IActionResult> ProgrammesHebdo(int? programmeId)
    {
        ViewBag.Programmes = await _svc.GetProgrammesAsync();
        return View(await _svc.GetProgrammesHebdoAsync(programmeId));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateProgrammeHebdo(int programmeId, DateOnly semaineDebut, DateOnly semaineFin)
    {
        var r = await _svc.CreateProgrammeHebdoAsync(programmeId, semaineDebut, semaineFin);
        TempData[r.Succeeded ? "Success" : "Error"] = r.Succeeded ? "Programme hebdomadaire créé." : r.Error;
        return RedirectToAction(nameof(ProgrammesHebdo), new { programmeId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> PublierProgrammeHebdo(int id, int? programmeId)
    {
        var r = await _svc.PublierProgrammeHebdoAsync(id, User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        TempData[r.Succeeded ? "Success" : "Error"] = r.Succeeded ? "Programme hebdomadaire publié." : r.Error;
        return RedirectToAction(nameof(ProgrammesHebdo), new { programmeId });
    }

    public async Task<IActionResult> Seances(int? programmeHebdoId)
    {
        ViewBag.ProgrammesHebdo = await _svc.GetProgrammesHebdoAsync();
        ViewBag.Enseignants = await _svc.GetEnseignantsAsync();
        ViewBag.Selected = programmeHebdoId;
        return View(await _svc.GetSeancesAsync(programmeHebdoId));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateSeance(int programmeHebdoId, DateOnly dateSeance, TimeOnly heureDebut, TimeOnly heureFin, string salle, int enseignantId)
    {
        var r = await _svc.CreateSeanceAsync(programmeHebdoId, dateSeance, heureDebut, heureFin, salle, enseignantId);
        TempData[r.Succeeded ? "Success" : "Error"] = r.Succeeded ? "Séance créée." : r.Error;
        return RedirectToAction(nameof(Seances), new { programmeHebdoId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> PublierSeance(int id, int? programmeHebdoId)
    {
        var r = await _svc.PublierSeanceAsync(id, User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        TempData[r.Succeeded ? "Success" : "Error"] = r.Succeeded ? "Séance publiée." : r.Error;
        return RedirectToAction(nameof(Seances), new { programmeHebdoId });
    }
}