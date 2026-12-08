using System.Security.Claims;
using System.Text;
using eCampus.web.Common;
using eCampus.web.Data;
using eCampus.web.Models.Enums;
using eCampus.web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace eCampus.web.Controllers;

[Authorize]
public class PresencesController : Controller
{
    private readonly IPresenceService _svc;
    private readonly IAcademieService _academie;
    private readonly ApplicationDbContext _db;
    public PresencesController(IPresenceService svc, IAcademieService academie, ApplicationDbContext db)
    { _svc = svc; _academie = academie; _db = db; }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // ENSEIGNANT
    [Authorize(Roles = AppRoles.Enseignant)]
    public async Task<IActionResult> MesSeances()
    {
        var enseignant = await _db.Enseignants.FirstOrDefaultAsync(e => e.UserId == UserId);
        if (enseignant == null) return View(new List<eCampus.web.Models.Seance>());
        var seances = await _db.Seances
            .Include(s => s.ProgrammeHebdomadaire).ThenInclude(ph => ph.Programme).ThenInclude(p => p.Matiere)
            .Include(s => s.ProgrammeHebdomadaire).ThenInclude(ph => ph.Programme).ThenInclude(p => p.Niveau)
            .Where(s => s.EnseignantId == enseignant.Id && s.EstPublie)
            .OrderByDescending(s => s.DateSeance).ThenBy(s => s.HeureDebut)
            .ToListAsync();
        return View(seances);
    }

    [Authorize(Roles = AppRoles.Enseignant)]
    [HttpGet]
    public async Task<IActionResult> Feuille(int seanceId)
    {
        var seance = await _svc.GetSeanceWithContextAsync(seanceId);
        if (seance == null) return NotFound();
        var enseignant = await _db.Enseignants.FirstOrDefaultAsync(e => e.UserId == UserId);
        if (enseignant == null || seance.EnseignantId != enseignant.Id) return Forbid();

        var etudiants = await _svc.GetEtudiantsPourSeanceAsync(seanceId);
        var feuilles = await _svc.GetFeuillesPourSeanceAsync(seanceId);
        ViewBag.Seance = seance;
        ViewBag.Feuilles = feuilles;
        return View(etudiants);
    }

    [Authorize(Roles = AppRoles.Enseignant)]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Enregistrer(int seanceId, int[] etudiantIds, string[] statuts, double[] heuresAbsence)
    {
        var saisies = new Dictionary<int, (StatutPresence statut, double heuresAbsence)>();
        for (int i = 0; i < etudiantIds.Length; i++)
        {
            var statut = Enum.Parse<StatutPresence>(statuts[i]);
            var h = i < heuresAbsence.Length ? heuresAbsence[i] : 0;
            saisies[etudiantIds[i]] = (statut, h);
        }
        var r = await _svc.EnregistrerFeuilleAsync(seanceId, UserId, saisies);
        TempData[r.Succeeded ? "Success" : "Error"] = r.Succeeded ? "Feuille de présence enregistrée." : r.Error;
        return RedirectToAction(nameof(Feuille), new { seanceId });
    }

    // RESPONSABLE PEDAGOGIQUE
    [Authorize(Roles = AppRoles.ResponsablePedagogique)]
    public async Task<IActionResult> Suivi(int? anneeId, int? classeId, int? matiereId, int? enseignantId, int? etudiantId)
    {
        ViewBag.Annees = await _academie.GetAnneesAsync();
        ViewBag.Classes = await _academie.GetClassesAsync();
        ViewBag.Matieres = await _academie.GetMatieresAsync();
        ViewBag.Enseignants = await _academie.GetEnseignantsAsync();
        ViewBag.Etudiants = await _academie.GetEtudiantsAsync();
        ViewBag.Alertes = await _svc.GetAlertesAsync();
        var rapport = await _svc.GetRapportAsync(anneeId, classeId, matiereId, enseignantId, etudiantId);
        return View(rapport);
    }

    [Authorize(Roles = AppRoles.ResponsablePedagogique)]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Corriger(int feuilleId, StatutPresence nouveauStatut, double heuresAbsence, string? motif, int seanceId)
    {
        var r = await _svc.CorrigerPresenceAsync(feuilleId, UserId, nouveauStatut, heuresAbsence, motif);
        TempData[r.Succeeded ? "Success" : "Error"] = r.Succeeded ? "Présence corrigée." : r.Error;
        return RedirectToAction(nameof(DetailsSeance), new { seanceId });
    }

    [Authorize(Roles = AppRoles.ResponsablePedagogique)]
    public async Task<IActionResult> DetailsSeance(int seanceId)
    {
        var seance = await _svc.GetSeanceWithContextAsync(seanceId);
        if (seance == null) return NotFound();
        var feuilles = await _db.FeuillesPresence
            .Include(f => f.Etudiant).ThenInclude(e => e.User)
            .Include(f => f.Corrections).ThenInclude(c => c.Auteur)
            .Where(f => f.SeanceId == seanceId).ToListAsync();
        ViewBag.Seance = seance;
        return View(feuilles);
    }

    [Authorize(Roles = AppRoles.ResponsablePedagogique)]
    public async Task<IActionResult> ExportCsv(int? anneeId, int? classeId, int? matiereId, int? enseignantId, int? etudiantId)
    {
        var rows = await _svc.GetRapportAsync(anneeId, classeId, matiereId, enseignantId, etudiantId);
        var sb = new StringBuilder();
        sb.AppendLine("Date;Matiere;Enseignant;Etudiant;Matricule;Statut;HeuresPresence;HeuresAbsence");
        foreach (var r in rows)
        {
            sb.AppendLine(string.Join(';', new[] {
                r.Seance.DateSeance.ToString("yyyy-MM-dd"),
                Escape(r.Seance.ProgrammeHebdomadaire.Programme.Matiere.Code),
                Escape((r.Seance.Enseignant.User?.Nom ?? "")+" "+(r.Seance.Enseignant.User?.Prenom ?? "")),
                Escape((r.Etudiant.User?.Nom ?? "")+" "+(r.Etudiant.User?.Prenom ?? "")),
                Escape(r.Etudiant.Matricule),
                r.Statut.ToString(),
                r.HeuresPresence.ToString(System.Globalization.CultureInfo.InvariantCulture),
                r.HeuresAbsence.ToString(System.Globalization.CultureInfo.InvariantCulture)
            }));
        }
        return File(Encoding.UTF8.GetBytes(sb.ToString()), "text/csv; charset=utf-8", "rapport-presences.csv");
    }

    [Authorize(Roles = AppRoles.ResponsablePedagogique)]
    public async Task<IActionResult> ExportExcel(int? anneeId, int? classeId, int? matiereId, int? enseignantId, int? etudiantId)
    {
        // Export Excel-compatible (CSV avec extension .xls pour ouverture Excel) - format simple
        var rows = await _svc.GetRapportAsync(anneeId, classeId, matiereId, enseignantId, etudiantId);
        var sb = new StringBuilder();
        sb.AppendLine("Date\tMatiere\tEnseignant\tEtudiant\tMatricule\tStatut\tHeuresPresence\tHeuresAbsence");
        foreach (var r in rows)
        {
            sb.AppendLine(string.Join('\t', new[] {
                r.Seance.DateSeance.ToString("yyyy-MM-dd"),
                r.Seance.ProgrammeHebdomadaire.Programme.Matiere.Code,
                (r.Seance.Enseignant.User?.Nom ?? "")+" "+(r.Seance.Enseignant.User?.Prenom ?? ""),
                (r.Etudiant.User?.Nom ?? "")+" "+(r.Etudiant.User?.Prenom ?? ""),
                r.Etudiant.Matricule,
                r.Statut.ToString(),
                r.HeuresPresence.ToString(System.Globalization.CultureInfo.InvariantCulture),
                r.HeuresAbsence.ToString(System.Globalization.CultureInfo.InvariantCulture)
            }));
        }
        return File(Encoding.UTF8.GetBytes(sb.ToString()), "application/vnd.ms-excel", "rapport-presences.xls");
    }

    [Authorize(Roles = AppRoles.ResponsablePedagogique)]
    public async Task<IActionResult> ExportPdf(int? anneeId, int? classeId, int? matiereId, int? enseignantId, int? etudiantId)
    {
        // Export HTML imprimable en PDF (navigateur -> Imprimer -> PDF). Simple et fonctionnel sans dépendance.
        var rows = await _svc.GetRapportAsync(anneeId, classeId, matiereId, enseignantId, etudiantId);
        var sb = new StringBuilder();
        sb.AppendLine("<html><head><meta charset='utf-8'><title>Rapport présences</title>");
        sb.AppendLine("<style>body{font-family:Arial,sans-serif;font-size:12px} table{border-collapse:collapse;width:100%} th,td{border:1px solid #999;padding:4px}</style></head><body>");
        sb.AppendLine("<h2>Rapport de présences - eCampus</h2>");
        sb.AppendLine($"<p>Généré le {DateTime.Now:yyyy-MM-dd HH:mm}</p>");
        sb.AppendLine("<table><thead><tr><th>Date</th><th>Matière</th><th>Enseignant</th><th>Étudiant</th><th>Matricule</th><th>Statut</th><th>H. présence</th><th>H. absence</th></tr></thead><tbody>");
        foreach (var r in rows)
        {
            var enseignantNom = (r.Seance.Enseignant.User?.Nom ?? "") + " " + (r.Seance.Enseignant.User?.Prenom ?? "");
            var etudiantNom = (r.Etudiant.User?.Nom ?? "") + " " + (r.Etudiant.User?.Prenom ?? "");
            sb.Append("<tr>");
            sb.Append($"<td>{r.Seance.DateSeance:yyyy-MM-dd}</td>");
            sb.Append($"<td>{System.Net.WebUtility.HtmlEncode(r.Seance.ProgrammeHebdomadaire.Programme.Matiere.Code)}</td>");
            sb.Append($"<td>{System.Net.WebUtility.HtmlEncode(enseignantNom)}</td>");
            sb.Append($"<td>{System.Net.WebUtility.HtmlEncode(etudiantNom)}</td>");
            sb.Append($"<td>{System.Net.WebUtility.HtmlEncode(r.Etudiant.Matricule)}</td>");
            sb.Append($"<td>{r.Statut}</td>");
            sb.Append($"<td>{r.HeuresPresence}</td>");
            sb.Append($"<td>{r.HeuresAbsence}</td>");
            sb.AppendLine("</tr>");
        }
        sb.AppendLine("</tbody></table><script>window.print()</script></body></html>");
        return File(Encoding.UTF8.GetBytes(sb.ToString()), "text/html; charset=utf-8", "rapport-presences.html");
    }

    // ETUDIANT
    [Authorize(Roles = AppRoles.Etudiant)]
    public async Task<IActionResult> MesPresences(int? anneeId)
    {
        var feuilles = await _svc.GetPresencesEtudiantAsync(UserId, anneeId);
        ViewBag.Annees = await _academie.GetAnneesAsync();
        var etudiant = await _db.Etudiants.FirstOrDefaultAsync(e => e.UserId == UserId);
        if (etudiant != null)
        {
            var anneeActive = anneeId ?? (await _db.AnneesAcademiques.FirstOrDefaultAsync(a => a.EstActive))?.Id;
            if (anneeActive.HasValue)
            {
                var stats = await _svc.GetStatsEtudiantAsync(etudiant.Id, anneeActive.Value);
                ViewBag.Prevues = stats.prevues; ViewBag.Presence = stats.presence; ViewBag.Absence = stats.absence; ViewBag.Taux = stats.taux;
            }
        }
        return View(feuilles);
    }

    private static string Escape(string s) => "\"" + s.Replace("\"", "\"\"") + "\"";
}
