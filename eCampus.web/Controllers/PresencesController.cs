using System.Globalization;
using System.IO.Compression;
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
            .Where(s => s.EnseignantId == enseignant.Id && s.EstPublie && s.ProgrammeHebdomadaire.EstPublie)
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
        sb.AppendLine("Date;Matiere;Enseignant;Etudiant;Matricule;Statut;HeuresPrevues;HeuresPresence;HeuresAbsence");
        foreach (var r in rows)
        {
            var heuresPrevues = (r.Seance.HeureFin - r.Seance.HeureDebut).TotalHours;
            sb.AppendLine(string.Join(';', new[] {
                r.Seance.DateSeance.ToString("yyyy-MM-dd"),
                Escape(r.Seance.ProgrammeHebdomadaire.Programme.Matiere.Code),
                Escape((r.Seance.Enseignant.User?.Nom ?? "")+" "+(r.Seance.Enseignant.User?.Prenom ?? "")),
                Escape((r.Etudiant.User?.Nom ?? "")+" "+(r.Etudiant.User?.Prenom ?? "")),
                Escape(r.Etudiant.Matricule),
                r.Statut.ToString(),
                heuresPrevues.ToString(CultureInfo.InvariantCulture),
                r.HeuresPresence.ToString(CultureInfo.InvariantCulture),
                r.HeuresAbsence.ToString(CultureInfo.InvariantCulture)
            }));
        }
        return File(Encoding.UTF8.GetBytes(sb.ToString()), "text/csv; charset=utf-8", "rapport-presences.csv");
    }

    [Authorize(Roles = AppRoles.ResponsablePedagogique)]
    public async Task<IActionResult> ExportExcel(int? anneeId, int? classeId, int? matiereId, int? enseignantId, int? etudiantId)
    {
        var rows = await _svc.GetRapportAsync(anneeId, classeId, matiereId, enseignantId, etudiantId);
        var headers = new[] { "Date", "Matiere", "Enseignant", "Etudiant", "Matricule", "Statut", "HeuresPrevues", "HeuresPresence", "HeuresAbsence" };
        var data = new List<string[]>();
        foreach (var r in rows)
        {
            var heuresPrevues = (r.Seance.HeureFin - r.Seance.HeureDebut).TotalHours;
            data.Add(new[]
            {
                r.Seance.DateSeance.ToString("yyyy-MM-dd"),
                r.Seance.ProgrammeHebdomadaire.Programme.Matiere.Code,
                (r.Seance.Enseignant.User?.Nom ?? "") + " " + (r.Seance.Enseignant.User?.Prenom ?? ""),
                (r.Etudiant.User?.Nom ?? "") + " " + (r.Etudiant.User?.Prenom ?? ""),
                r.Etudiant.Matricule,
                r.Statut.ToString(),
                heuresPrevues.ToString(CultureInfo.InvariantCulture),
                r.HeuresPresence.ToString(CultureInfo.InvariantCulture),
                r.HeuresAbsence.ToString(CultureInfo.InvariantCulture)
            });
        }

        var bytes = BuildSimpleXlsx(headers, data);
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "rapport-presences.xlsx");
    }

    [Authorize(Roles = AppRoles.ResponsablePedagogique)]
    public async Task<IActionResult> ExportPdf(int? anneeId, int? classeId, int? matiereId, int? enseignantId, int? etudiantId)
    {
        var rows = await _svc.GetRapportAsync(anneeId, classeId, matiereId, enseignantId, etudiantId);
        var lines = new List<string>
        {
            "Rapport de présences - eCampus",
            $"Généré le {DateTime.Now:yyyy-MM-dd HH:mm}",
            "Colonnes: Date | Matière | Enseignant | Étudiant | Matricule | Statut | H.Prévues | H.Présence | H.Absence",
            ""
        };
        foreach (var r in rows)
        {
            var heuresPrevues = (r.Seance.HeureFin - r.Seance.HeureDebut).TotalHours;
            var enseignantNom = ((r.Seance.Enseignant.User?.Nom ?? "") + " " + (r.Seance.Enseignant.User?.Prenom ?? "")).Trim();
            var etudiantNom = ((r.Etudiant.User?.Nom ?? "") + " " + (r.Etudiant.User?.Prenom ?? "")).Trim();
            lines.Add($"{r.Seance.DateSeance:yyyy-MM-dd} | {r.Seance.ProgrammeHebdomadaire.Programme.Matiere.Code} | {enseignantNom} | {etudiantNom} | {r.Etudiant.Matricule} | {r.Statut} | {heuresPrevues.ToString(CultureInfo.InvariantCulture)} | {r.HeuresPresence.ToString(CultureInfo.InvariantCulture)} | {r.HeuresAbsence.ToString(CultureInfo.InvariantCulture)}");
        }
        if (rows.Count == 0) lines.Add("Aucune donnée.");

        var bytes = BuildSimplePdf(lines);
        return File(bytes, "application/pdf", "rapport-presences.pdf");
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

    private static byte[] BuildSimpleXlsx(string[] headers, List<string[]> rows)
    {
        static string CellRef(int colIndex, int rowIndex)
        {
            // supports A..Z
            var col = ((char)('A' + colIndex)).ToString();
            return col + rowIndex;
        }
        static string XmlEsc(string? v) => System.Security.SecurityElement.Escape(v ?? string.Empty) ?? string.Empty;

        var sb = new StringBuilder();
        sb.Append("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
        sb.Append("<worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">");
        sb.Append("<sheetData>");

        int rowNum = 1;
        sb.Append($"<row r=\"{rowNum}\">");
        for (int c = 0; c < headers.Length; c++)
            sb.Append($"<c r=\"{CellRef(c, rowNum)}\" t=\"inlineStr\"><is><t>{XmlEsc(headers[c])}</t></is></c>");
        sb.Append("</row>");

        foreach (var row in rows)
        {
            rowNum++;
            sb.Append($"<row r=\"{rowNum}\">");
            for (int c = 0; c < row.Length; c++)
                sb.Append($"<c r=\"{CellRef(c, rowNum)}\" t=\"inlineStr\"><is><t>{XmlEsc(row[c])}</t></is></c>");
            sb.Append("</row>");
        }

        sb.Append("</sheetData></worksheet>");
        var sheetXml = sb.ToString();

        using var ms = new MemoryStream();
        using (var zip = new ZipArchive(ms, ZipArchiveMode.Create, true))
        {
            void Add(string path, string content, string? contentType = null)
            {
                var entry = zip.CreateEntry(path);
                using var es = entry.Open();
                var bytes = Encoding.UTF8.GetBytes(content);
                es.Write(bytes, 0, bytes.Length);
            }

            Add("[Content_Types].xml",
                "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                "<Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\">" +
                "<Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/>" +
                "<Default Extension=\"xml\" ContentType=\"application/xml\"/>" +
                "<Override PartName=\"/xl/workbook.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml\"/>" +
                "<Override PartName=\"/xl/worksheets/sheet1.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml\"/>" +
                "<Override PartName=\"/xl/styles.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml\"/>" +
                "</Types>");

            Add("_rels/.rels",
                "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">" +
                "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"xl/workbook.xml\"/>" +
                "</Relationships>");

            Add("xl/workbook.xml",
                "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                "<workbook xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\">" +
                "<sheets><sheet name=\"Presences\" sheetId=\"1\" r:id=\"rId1\"/></sheets></workbook>");

            Add("xl/_rels/workbook.xml.rels",
                "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">" +
                "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet\" Target=\"worksheets/sheet1.xml\"/>" +
                "<Relationship Id=\"rId2\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles\" Target=\"styles.xml\"/>" +
                "</Relationships>");

            Add("xl/styles.xml",
                "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                "<styleSheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">" +
                "<fonts count=\"1\"><font><sz val=\"11\"/><name val=\"Calibri\"/></font></fonts>" +
                "<fills count=\"2\"><fill><patternFill patternType=\"none\"/></fill><fill><patternFill patternType=\"gray125\"/></fill></fills>" +
                "<borders count=\"1\"><border/></borders>" +
                "<cellStyleXfs count=\"1\"><xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\"/></cellStyleXfs>" +
                "<cellXfs count=\"1\"><xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\"/></cellXfs>" +
                "</styleSheet>");

            Add("xl/worksheets/sheet1.xml", sheetXml);
        }

        return ms.ToArray();
    }

    private static byte[] BuildSimplePdf(List<string> lines)
    {
        // Minimal PDF (single page, Helvetica). Enough for a downloadable .pdf report.
        static string PdfEsc(string s) => s.Replace("\\", "\\\\").Replace("(", "\\(").Replace(")", "\\)").Replace("\r", " ").Replace("\n", " ");
        static string ToLatin1(string s)
        {
            var chars = s.Select(c => c <= 255 ? c : '?').ToArray();
            return new string(chars);
        }

        var text = new StringBuilder();
        text.Append("BT /F1 9 Tf 40 800 Td 12 TL ");
        for (int i = 0; i < lines.Count; i++)
        {
            if (i > 0) text.Append("T* ");
            text.Append('(').Append(PdfEsc(ToLatin1(lines[i]))).Append(") Tj ");
        }
        text.Append("ET");
        var content = text.ToString();
        var contentBytes = Encoding.Latin1.GetBytes(content);

        var objects = new List<string>();
        objects.Add("1 0 obj << /Type /Catalog /Pages 2 0 R >> endobj\n");
        objects.Add("2 0 obj << /Type /Pages /Kids [3 0 R] /Count 1 >> endobj\n");
        objects.Add("3 0 obj << /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Resources << /Font << /F1 4 0 R >> >> /Contents 5 0 R >> endobj\n");
        objects.Add("4 0 obj << /Type /Font /Subtype /Type1 /BaseFont /Helvetica >> endobj\n");
        objects.Add($"5 0 obj << /Length {contentBytes.Length} >> stream\n{content}\nendstream endobj\n");

        using var ms = new MemoryStream();
        void Write(string s) { var b = Encoding.Latin1.GetBytes(s); ms.Write(b, 0, b.Length); }
        Write("%PDF-1.4\n");
        var offsets = new List<long>();
        foreach (var obj in objects)
        {
            offsets.Add(ms.Position);
            Write(obj);
        }
        var xrefPos = ms.Position;
        Write($"xref\n0 {objects.Count + 1}\n");
        Write("0000000000 65535 f \n");
        foreach (var off in offsets)
            Write($"{off:D10} 00000 n \n");
        Write($"trailer << /Size {objects.Count + 1} /Root 1 0 R >>\nstartxref\n{xrefPos}\n%%EOF");
        return ms.ToArray();
    }
}
