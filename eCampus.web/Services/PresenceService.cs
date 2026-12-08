using eCampus.web.Common;
using eCampus.web.Data;
using eCampus.web.Models;
using eCampus.web.Models.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace eCampus.web.Services;

public interface IPresenceService
{
    Task<Seance?> GetSeanceWithContextAsync(int seanceId);
    Task<List<Etudiant>> GetEtudiantsPourSeanceAsync(int seanceId);
    Task<List<FeuillePresence>> GetFeuillesPourSeanceAsync(int seanceId);
    Task<ServiceResult> EnregistrerFeuilleAsync(int seanceId, string enseignantUserId, Dictionary<int, (StatutPresence statut, double heuresAbsence)> saisies);
    Task<ServiceResult> CorrigerPresenceAsync(int feuilleId, string rpUserId, StatutPresence nouveauStatut, double heuresAbsence, string? motif);
    Task<List<AlerteAbsence>> GetAlertesAsync();
    Task<(double prevues, double presence, double absence, double taux)> GetStatsEtudiantAsync(int etudiantId, int anneeId);
    Task<List<FeuillePresence>> GetPresencesEtudiantAsync(string userId, int? anneeId = null);
    Task<List<FeuillePresence>> GetRapportAsync(int? anneeId, int? classeId, int? matiereId, int? enseignantId, int? etudiantId);
}

public class PresenceService : IPresenceService
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;
    public PresenceService(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    { _db = db; _userManager = userManager; }

    public Task<Seance?> GetSeanceWithContextAsync(int seanceId) =>
        _db.Seances
            .Include(s => s.ProgrammeHebdomadaire).ThenInclude(ph => ph.Programme).ThenInclude(p => p.Matiere)
            .Include(s => s.ProgrammeHebdomadaire).ThenInclude(ph => ph.Programme).ThenInclude(p => p.Niveau)
            .Include(s => s.ProgrammeHebdomadaire).ThenInclude(ph => ph.Programme).ThenInclude(p => p.AnneeAcademique)
            .Include(s => s.Enseignant).ThenInclude(e => e.User)
            .FirstOrDefaultAsync(s => s.Id == seanceId);

    public async Task<List<Etudiant>> GetEtudiantsPourSeanceAsync(int seanceId)
    {
        var seance = await GetSeanceWithContextAsync(seanceId);
        if (seance == null) return new();
        var prog = seance.ProgrammeHebdomadaire.Programme;
        // étudiants inscrits dans une classe du même niveau pour l'année académique
        return await _db.Inscriptions
            .Include(i => i.Etudiant).ThenInclude(e => e.User)
            .Include(i => i.Classe)
            .Where(i => i.AnneeAcademiqueId == prog.AnneeAcademiqueId && i.Classe.NiveauId == prog.NiveauId)
            .Select(i => i.Etudiant)
            .Distinct()
            .OrderBy(e => e.User.Nom).ThenBy(e => e.User.Prenom)
            .ToListAsync();
    }

    public Task<List<FeuillePresence>> GetFeuillesPourSeanceAsync(int seanceId) =>
        _db.FeuillesPresence.Include(f => f.Etudiant).ThenInclude(e => e.User)
            .Where(f => f.SeanceId == seanceId).ToListAsync();

    public async Task<ServiceResult> EnregistrerFeuilleAsync(int seanceId, string enseignantUserId, Dictionary<int, (StatutPresence statut, double heuresAbsence)> saisies)
    {
        var enseignant = await _db.Enseignants.FirstOrDefaultAsync(e => e.UserId == enseignantUserId);
        if (enseignant == null) return new(false, "Compte enseignant introuvable.");

        var seance = await GetSeanceWithContextAsync(seanceId);
        if (seance == null) return new(false, "Séance introuvable.");
        if (seance.EnseignantId != enseignant.Id) return new(false, "Vous n'êtes pas autorisé à enregistrer la présence pour cette séance.");
        if (!seance.EstPublie || !seance.ProgrammeHebdomadaire.EstPublie) return new(false, "La séance et son programme hebdomadaire doivent être publiés.");

        var duree = (seance.HeureFin - seance.HeureDebut).TotalHours;
        if (duree <= 0) return new(false, "Durée de séance invalide.");

        // liste officielle des étudiants inscrits
        var etudiants = await GetEtudiantsPourSeanceAsync(seanceId);
        var idsAutorises = etudiants.Select(e => e.Id).ToHashSet();

        // empêcher double enregistrement global de la feuille? On enregistre par étudiant; unique composite protège
        foreach (var kv in saisies)
        {
            if (!idsAutorises.Contains(kv.Key))
                return new(false, "Un étudiant saisi n'appartient pas à la liste officielle de la séance.");
        }

        foreach (var etudiant in etudiants)
        {
            if (!saisies.TryGetValue(etudiant.Id, out var s))
                return new(false, $"Statut de présence manquant pour {etudiant.User?.Nom} {etudiant.User?.Prenom}.");

            if (s.statut == StatutPresence.AbsencePartielle)
            {
                if (s.heuresAbsence < 0 || s.heuresAbsence > duree)
                    return new(false, "Les heures d'absence doivent être entre 0 et la durée de la séance.");
                if (s.heuresAbsence == 0) s.statut = StatutPresence.Present;
                if (Math.Abs(s.heuresAbsence - duree) < 0.0001) s.statut = StatutPresence.Absent;
            }

            double heuresAbsence = s.statut switch
            {
                StatutPresence.Present => 0,
                StatutPresence.Absent => duree,
                StatutPresence.AbsencePartielle => s.heuresAbsence,
                _ => 0
            };
            double heuresPresence = Math.Round(duree - heuresAbsence, 2);
            heuresAbsence = Math.Round(heuresAbsence, 2);

            var existing = await _db.FeuillesPresence.FirstOrDefaultAsync(f => f.SeanceId == seanceId && f.EtudiantId == etudiant.Id);
            if (existing != null)
                return new(false, "La feuille de présence a déjà été enregistrée pour cette séance. Seul le responsable pédagogique peut corriger.");

            _db.FeuillesPresence.Add(new FeuillePresence
            {
                SeanceId = seanceId,
                EtudiantId = etudiant.Id,
                Statut = s.statut,
                HeuresAbsence = heuresAbsence,
                HeuresPresence = heuresPresence,
                EnregistreParUserId = enseignantUserId,
                EnregistreLeUtc = DateTime.UtcNow
            });
        }

        await _db.SaveChangesAsync();

        // Alerte 15h : une seule fois par étudiant (par année)
        var anneeId = seance.ProgrammeHebdomadaire.Programme.AnneeAcademiqueId;
        foreach (var etudiant in etudiants)
        {
            await DeclencherAlerteSiSeuilAsync(etudiant.Id, anneeId);
        }
        await _db.SaveChangesAsync();

        return new(true);
    }

    private async Task DeclencherAlerteSiSeuilAsync(int etudiantId, int anneeId)
    {
        bool existe = await _db.AlertesAbsence.AnyAsync(a => a.EtudiantId == etudiantId && a.AnneeAcademiqueId == anneeId);
        if (existe) return; // une seule fois

        var cumul = await CalculerCumulAbsenceAsync(etudiantId, anneeId);
        if (cumul >= AppConstants.SeuilAlerteAbsenceHeures)
        {
            _db.AlertesAbsence.Add(new AlerteAbsence
            {
                EtudiantId = etudiantId,
                AnneeAcademiqueId = anneeId,
                CumulHeuresAbsence = cumul,
                SeuilHeures = AppConstants.SeuilAlerteAbsenceHeures,
                DeclencheeLeUtc = DateTime.UtcNow
            });
        }
    }

    private async Task<double> CalculerCumulAbsenceAsync(int etudiantId, int anneeId)
    {
        // somme des heures d'absence sur les séances de l'année
        var feuilles = await _db.FeuillesPresence
            .Include(f => f.Seance).ThenInclude(s => s.ProgrammeHebdomadaire).ThenInclude(ph => ph.Programme)
            .Where(f => f.EtudiantId == etudiantId && f.Seance.ProgrammeHebdomadaire.Programme.AnneeAcademiqueId == anneeId)
            .ToListAsync();
        return feuilles.Sum(f => f.HeuresAbsence);
    }

    public async Task<ServiceResult> CorrigerPresenceAsync(int feuilleId, string rpUserId, StatutPresence nouveauStatut, double heuresAbsence, string? motif)
    {
        var rp = await _userManager.FindByIdAsync(rpUserId);
        if (rp == null || !await _userManager.IsInRoleAsync(rp, AppRoles.ResponsablePedagogique))
            return new(false, "Seul le responsable pédagogique peut corriger une présence.");

        var feuille = await _db.FeuillesPresence
            .Include(f => f.Seance).ThenInclude(s => s.ProgrammeHebdomadaire).ThenInclude(ph => ph.Programme)
            .FirstOrDefaultAsync(f => f.Id == feuilleId);
        if (feuille == null) return new(false, "Feuille de présence introuvable.");

        var duree = (feuille.Seance.HeureFin - feuille.Seance.HeureDebut).TotalHours;
        if (nouveauStatut == StatutPresence.AbsencePartielle)
        {
            if (heuresAbsence < 0 || heuresAbsence > duree)
                return new(false, "Les heures d'absence doivent être entre 0 et la durée de la séance.");
        }

        double newAbs = nouveauStatut switch
        {
            StatutPresence.Present => 0,
            StatutPresence.Absent => duree,
            StatutPresence.AbsencePartielle => heuresAbsence,
            _ => 0
        };
        double newPres = Math.Round(duree - newAbs, 2);
        newAbs = Math.Round(newAbs, 2);

        // historiser
        _db.CorrectionsPresence.Add(new CorrectionPresence
        {
            FeuillePresenceId = feuille.Id,
            AncienStatut = feuille.Statut,
            AnciennesHeuresAbsence = feuille.HeuresAbsence,
            AnciennesHeuresPresence = feuille.HeuresPresence,
            NouveauStatut = nouveauStatut,
            NouvellesHeuresAbsence = newAbs,
            NouvellesHeuresPresence = newPres,
            AuteurUserId = rpUserId,
            DateCorrectionUtc = DateTime.UtcNow,
            Motif = motif
        });

        feuille.Statut = nouveauStatut;
        feuille.HeuresAbsence = newAbs;
        feuille.HeuresPresence = newPres;
        feuille.ModifieLeUtc = DateTime.UtcNow;
        feuille.ModifieParUserId = rpUserId;

        await _db.SaveChangesAsync();

        // Répercussion alerte: ne pas régénérer si déjà existante. (spec: une seule fois)
        // Si correction fait passer sous seuil avant alerte? alerte n'existe pas => peut se déclencher plus tard.
        var anneeId = feuille.Seance.ProgrammeHebdomadaire.Programme.AnneeAcademiqueId;
        await DeclencherAlerteSiSeuilAsync(feuille.EtudiantId, anneeId);
        await _db.SaveChangesAsync();

        return new(true);
    }

    public Task<List<AlerteAbsence>> GetAlertesAsync() =>
        _db.AlertesAbsence
            .Include(a => a.Etudiant).ThenInclude(e => e.User)
            .Include(a => a.AnneeAcademique)
            .OrderByDescending(a => a.DeclencheeLeUtc)
            .ToListAsync();

    public async Task<(double prevues, double presence, double absence, double taux)> GetStatsEtudiantAsync(int etudiantId, int anneeId)
    {
        var feuilles = await _db.FeuillesPresence
            .Include(f => f.Seance).ThenInclude(s => s.ProgrammeHebdomadaire).ThenInclude(ph => ph.Programme)
            .Where(f => f.EtudiantId == etudiantId && f.Seance.ProgrammeHebdomadaire.Programme.AnneeAcademiqueId == anneeId)
            .ToListAsync();
        var presence = feuilles.Sum(f => f.HeuresPresence);
        var absence = feuilles.Sum(f => f.HeuresAbsence);

        // Heures prévues = séances planifiées des programmes hebdomadaires publiés (année + niveau de l'inscription)
        double prevues = 0;
        var inscription = await _db.Inscriptions
            .Include(i => i.Classe)
            .FirstOrDefaultAsync(i => i.EtudiantId == etudiantId && i.AnneeAcademiqueId == anneeId);
        if (inscription != null)
        {
            var niveauId = inscription.Classe.NiveauId;
            var seancesPlanifiees = await _db.Seances
                .Include(s => s.ProgrammeHebdomadaire).ThenInclude(ph => ph.Programme)
                .Where(s => s.EstPublie
                    && s.ProgrammeHebdomadaire.EstPublie
                    && s.ProgrammeHebdomadaire.Programme.AnneeAcademiqueId == anneeId
                    && s.ProgrammeHebdomadaire.Programme.NiveauId == niveauId)
                .ToListAsync();
            // SQLite: somme TimeSpan en mémoire
            prevues = seancesPlanifiees.Sum(s => (s.HeureFin - s.HeureDebut).TotalHours);
        }

        var taux = prevues <= 0 ? 0 : Math.Round((presence / prevues) * 100, 2);
        return (Math.Round(prevues, 2), Math.Round(presence, 2), Math.Round(absence, 2), taux);
    }

    public async Task<List<FeuillePresence>> GetPresencesEtudiantAsync(string userId, int? anneeId = null)
    {
        var etudiant = await _db.Etudiants.FirstOrDefaultAsync(e => e.UserId == userId);
        if (etudiant == null) return new();
        var q = _db.FeuillesPresence
            .Include(f => f.Seance).ThenInclude(s => s.ProgrammeHebdomadaire).ThenInclude(ph => ph.Programme).ThenInclude(p => p.Matiere)
            .Include(f => f.Seance).ThenInclude(s => s.Enseignant).ThenInclude(e => e.User)
            .Where(f => f.EtudiantId == etudiant.Id);
        if (anneeId.HasValue)
            q = q.Where(f => f.Seance.ProgrammeHebdomadaire.Programme.AnneeAcademiqueId == anneeId.Value);
        return await q.OrderByDescending(f => f.Seance.DateSeance).ToListAsync();
    }

    public async Task<List<FeuillePresence>> GetRapportAsync(int? anneeId, int? classeId, int? matiereId, int? enseignantId, int? etudiantId)
    {
        var q = _db.FeuillesPresence
            .Include(f => f.Etudiant).ThenInclude(e => e.User)
            .Include(f => f.Seance).ThenInclude(s => s.ProgrammeHebdomadaire).ThenInclude(ph => ph.Programme).ThenInclude(p => p.Matiere)
            .Include(f => f.Seance).ThenInclude(s => s.ProgrammeHebdomadaire).ThenInclude(ph => ph.Programme).ThenInclude(p => p.AnneeAcademique)
            .Include(f => f.Seance).ThenInclude(s => s.Enseignant).ThenInclude(e => e.User)
            .AsQueryable();

        if (anneeId.HasValue) q = q.Where(f => f.Seance.ProgrammeHebdomadaire.Programme.AnneeAcademiqueId == anneeId.Value);
        if (matiereId.HasValue) q = q.Where(f => f.Seance.ProgrammeHebdomadaire.Programme.MatiereId == matiereId.Value);
        if (enseignantId.HasValue) q = q.Where(f => f.Seance.EnseignantId == enseignantId.Value);
        if (etudiantId.HasValue) q = q.Where(f => f.EtudiantId == etudiantId.Value);
        if (classeId.HasValue)
        {
            // filtrer par classe via inscription sur même année
            q = q.Where(f => _db.Inscriptions.Any(i =>
                i.EtudiantId == f.EtudiantId &&
                i.ClasseId == classeId.Value &&
                i.AnneeAcademiqueId == f.Seance.ProgrammeHebdomadaire.Programme.AnneeAcademiqueId));
        }

        return await q.OrderByDescending(f => f.Seance.DateSeance).ToListAsync();
    }
}
