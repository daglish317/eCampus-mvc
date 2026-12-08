using eCampus.web.Common;
using eCampus.web.Data;
using eCampus.web.Models;
using eCampus.web.Models.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace eCampus.web.Services;

public interface ICahierTexteService
{
    Task<EntreeCahierTexte?> GetEntreeByIdAsync(int id);
    Task<(ServiceResult Result, int? EntreeId)> OuvrirOuCreerEntreeAsync(int seanceId, string userId);
    Task<ServiceResult> EnregistrerBrouillonAsync(int entreeId, string userId, string? contenu, string? real, string? prevu);
    Task<ServiceResult> SoumettreAsync(int entreeId, string userId);
    Task<ServiceResult> ValiderAsync(int entreeId, string rpUserId);
    Task<ServiceResult> RetournerAsync(int entreeId, string rpUserId, string commentaire);
    Task<List<Seance>> GetSeancesEnseignantAsync(string userId);
    Task<List<EntreeCahierTexte>> GetFileValidationAsync();
    Task<List<EntreeCahierTexte>> GetConsultationEtudiantAsync(string userId);
    Task<object> GetSuiviProgrammeAsync(int programmeId);
}

public class CahierTexteService : ICahierTexteService
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;
    public CahierTexteService(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    private async Task<bool> IsResponsablePedagogiqueAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        return user != null && await _userManager.IsInRoleAsync(user, AppRoles.ResponsablePedagogique);
    }

    public Task<EntreeCahierTexte?> GetEntreeByIdAsync(int id) =>
        _db.EntreesCahiersTextes
            .Include(e => e.CahierTexte).ThenInclude(c => c.Programme).ThenInclude(p => p.Matiere)
            .Include(e => e.CahierTexte).ThenInclude(c => c.Programme).ThenInclude(p => p.Niveau)
            .Include(e => e.Seance).ThenInclude(s => s.ProgrammeHebdomadaire)
            .Include(e => e.Seance).ThenInclude(s => s.Enseignant).ThenInclude(en => en.User)
            .Include(e => e.AuteurEnseignant).ThenInclude(en => en.User)
            .Include(e => e.Decisions).ThenInclude(d => d.Auteur)
            .FirstOrDefaultAsync(e => e.Id == id);

    public async Task<List<Seance>> GetSeancesEnseignantAsync(string userId)
    {
        var enseignant = await _db.Enseignants.FirstOrDefaultAsync(e => e.UserId == userId);
        if (enseignant == null) return new();
        return await _db.Seances
            .Include(s => s.ProgrammeHebdomadaire).ThenInclude(ph => ph.Programme).ThenInclude(p => p.Matiere)
            .Include(s => s.ProgrammeHebdomadaire).ThenInclude(ph => ph.Programme).ThenInclude(p => p.Niveau)
            .Include(s => s.EntreeCahier)
            .Where(s => s.EnseignantId == enseignant.Id && s.EstPublie && s.ProgrammeHebdomadaire.EstPublie)
            .OrderByDescending(s => s.DateSeance).ThenBy(s => s.HeureDebut)
            .ToListAsync();
    }

    public async Task<(ServiceResult Result, int? EntreeId)> OuvrirOuCreerEntreeAsync(int seanceId, string userId)
    {
        var enseignant = await _db.Enseignants.FirstOrDefaultAsync(e => e.UserId == userId);
        if (enseignant == null) return (new ServiceResult(false, "Compte enseignant introuvable."), null);

        var seance = await _db.Seances
            .Include(s => s.ProgrammeHebdomadaire).ThenInclude(ph => ph.Programme)
            .FirstOrDefaultAsync(s => s.Id == seanceId);
        if (seance == null) return (new ServiceResult(false, "Séance introuvable."), null);

        // Conditions d'ouverture
        if (seance.EnseignantId != enseignant.Id)
            return (new ServiceResult(false, "Vous n'êtes pas l'enseignant titulaire de cette séance."), null);
        if (!seance.EstPublie) return (new ServiceResult(false, "La séance n'est pas publiée."), null);
        if (!seance.ProgrammeHebdomadaire.EstPublie) return (new ServiceResult(false, "Le programme hebdomadaire n'est pas publié."), null);
        if (seance.DateSeance > DateOnly.FromDateTime(DateTime.Today))
            return (new ServiceResult(false, "La séance est dans le futur."), null);
        if (!seance.ProgrammeHebdomadaire.Programme.EstActif)
            return (new ServiceResult(false, "Le programme n'est pas actif."), null);

        bool affecte = await _db.AffectationsEnseignants.AnyAsync(a =>
            a.EnseignantId == enseignant.Id &&
            a.ProgrammeId == seance.ProgrammeHebdomadaire.ProgrammeId &&
            a.DateDebut <= seance.DateSeance &&
            (a.DateFin == null || a.DateFin >= seance.DateSeance));
        if (!affecte) return (new ServiceResult(false, "Vous n'êtes pas affecté à ce programme à la date de la séance."), null);

        // Création idempotente du cahier (un seul par programme)
        var programmeId = seance.ProgrammeHebdomadaire.ProgrammeId;
        var cahier = await _db.CahiersTextes.FirstOrDefaultAsync(c => c.ProgrammeId == programmeId);
        if (cahier == null)
        {
            cahier = new CahierTexte { ProgrammeId = programmeId };
            _db.CahiersTextes.Add(cahier);
            try { await _db.SaveChangesAsync(); }
            catch (DbUpdateException)
            {
                _db.Entry(cahier).State = EntityState.Detached;
                cahier = await _db.CahiersTextes.FirstAsync(c => c.ProgrammeId == programmeId);
            }
        }

        var entree = await _db.EntreesCahiersTextes.FirstOrDefaultAsync(e => e.SeanceId == seanceId);
        if (entree == null)
        {
            entree = new EntreeCahierTexte
            {
                CahierTexteId = cahier.Id,
                SeanceId = seanceId,
                AuteurEnseignantId = enseignant.Id,
                Statut = StatutEntreeCahier.EnPreparation
            };
            _db.EntreesCahiersTextes.Add(entree);
            try { await _db.SaveChangesAsync(); }
            catch (DbUpdateException)
            {
                _db.Entry(entree).State = EntityState.Detached;
                entree = await _db.EntreesCahiersTextes.FirstAsync(e => e.SeanceId == seanceId);
            }
        }
        else
        {
            // Reprise après remplacement: si EnPreparation ou Retourne, le titulaire courant peut reprendre
            if ((entree.Statut == StatutEntreeCahier.EnPreparation || entree.Statut == StatutEntreeCahier.Retourne)
                && entree.AuteurEnseignantId != enseignant.Id)
            {
                entree.AuteurEnseignantId = enseignant.Id;
                entree.UpdatedAtUtc = DateTime.UtcNow;
                await _db.SaveChangesAsync();
            }
            // Si EnAttente ou Valide, auteur d'origine conservé, pas de modification
        }

        entree = await GetEntreeByIdAsync(entree.Id) ?? entree;
        return (new ServiceResult(true), entree.Id);
    }

    private async Task<(ServiceResult? error, EntreeCahierTexte? entree, Enseignant? enseignant)> GetEditableEntreeAsync(int entreeId, string userId)
    {
        var enseignant = await _db.Enseignants.FirstOrDefaultAsync(e => e.UserId == userId);
        if (enseignant == null) return (new(false, "Compte enseignant introuvable."), null, null);
        var entree = await _db.EntreesCahiersTextes.Include(e => e.Seance).FirstOrDefaultAsync(e => e.Id == entreeId);
        if (entree == null) return (new(false, "Entrée introuvable."), null, null);

        // Titulaire de la séance
        if (entree.Seance.EnseignantId != enseignant.Id)
            return (new(false, "Vous n'êtes pas le titulaire de cette séance."), null, null);

        // Seul l'auteur peut modifier (et reprise déjà gérée à l'ouverture)
        if (entree.AuteurEnseignantId != enseignant.Id)
            return (new(false, "Seul l'auteur peut modifier cette entrée."), null, null);

        if (entree.Statut == StatutEntreeCahier.EnAttente || entree.Statut == StatutEntreeCahier.Valide)
            return (new(false, "Cette entrée est figée (en attente ou validée)."), null, null);

        return (null, entree, enseignant);
    }

    public async Task<ServiceResult> EnregistrerBrouillonAsync(int entreeId, string userId, string? contenu, string? real, string? prevu)
    {
        var (error, entree, _) = await GetEditableEntreeAsync(entreeId, userId);
        if (error != null) return error;
        entree!.ContenuEnseigne = contenu;
        entree.ActivitesRealisees = real;
        entree.ActivitesPrevues = prevu;
        entree.UpdatedAtUtc = DateTime.UtcNow;
        // Enregistrer ne change pas le statut
        if (entree.Statut == StatutEntreeCahier.NonRempli)
            entree.Statut = StatutEntreeCahier.EnPreparation;
        await _db.SaveChangesAsync();
        return new(true);
    }

    public async Task<ServiceResult> SoumettreAsync(int entreeId, string userId)
    {
        var (error, entree, _) = await GetEditableEntreeAsync(entreeId, userId);
        if (error != null) return error;
        if (string.IsNullOrWhiteSpace(entree!.ContenuEnseigne))
            return new(false, "Le contenu enseigné est obligatoire pour soumettre.");
        entree.Statut = StatutEntreeCahier.EnAttente;
        entree.SoumisLeUtc = DateTime.UtcNow;
        entree.SoumisParUserId = userId;
        entree.UpdatedAtUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return new(true);
    }

    public async Task<ServiceResult> ValiderAsync(int entreeId, string rpUserId)
    {
        if (!await IsResponsablePedagogiqueAsync(rpUserId))
            return new(false, "Action réservée au responsable pédagogique.");
        var entree = await _db.EntreesCahiersTextes.FindAsync(entreeId);
        if (entree == null) return new(false, "Entrée introuvable.");
        if (entree.Statut != StatutEntreeCahier.EnAttente)
            return new(false, "Seule une entrée en attente peut être validée.");

        entree.Statut = StatutEntreeCahier.Valide;
        entree.UpdatedAtUtc = DateTime.UtcNow;
        _db.DecisionsCahiersTextes.Add(new DecisionCahierTexte
        {
            EntreeCahierTexteId = entree.Id,
            TypeDecision = TypeDecisionCahier.Valide,
            AuteurUserId = rpUserId,
            DateDecisionUtc = DateTime.UtcNow
        });
        await _db.SaveChangesAsync();
        return new(true);
    }

    public async Task<ServiceResult> RetournerAsync(int entreeId, string rpUserId, string commentaire)
    {
        if (!await IsResponsablePedagogiqueAsync(rpUserId))
            return new(false, "Action réservée au responsable pédagogique.");
        if (string.IsNullOrWhiteSpace(commentaire))
            return new(false, "Le commentaire est obligatoire pour retourner une entrée.");
        var entree = await _db.EntreesCahiersTextes.FindAsync(entreeId);
        if (entree == null) return new(false, "Entrée introuvable.");
        if (entree.Statut != StatutEntreeCahier.EnAttente)
            return new(false, "Seule une entrée en attente peut être retournée.");

        entree.Statut = StatutEntreeCahier.Retourne;
        entree.UpdatedAtUtc = DateTime.UtcNow;
        _db.DecisionsCahiersTextes.Add(new DecisionCahierTexte
        {
            EntreeCahierTexteId = entree.Id,
            TypeDecision = TypeDecisionCahier.Retourne,
            Commentaire = commentaire.Trim(),
            AuteurUserId = rpUserId,
            DateDecisionUtc = DateTime.UtcNow
        });
        await _db.SaveChangesAsync();
        return new(true);
    }

    public async Task<List<EntreeCahierTexte>> GetFileValidationAsync()
    {
        return await _db.EntreesCahiersTextes
            .Include(e => e.Seance).ThenInclude(s => s.ProgrammeHebdomadaire).ThenInclude(ph => ph.Programme).ThenInclude(p => p.Matiere)
            .Include(e => e.Seance).ThenInclude(s => s.ProgrammeHebdomadaire).ThenInclude(ph => ph.Programme).ThenInclude(p => p.Niveau)
            .Include(e => e.AuteurEnseignant).ThenInclude(a => a.User)
            .Where(e => e.Statut == StatutEntreeCahier.EnAttente)
            .OrderBy(e => e.SoumisLeUtc)
            .ToListAsync();
    }

    public async Task<List<EntreeCahierTexte>> GetConsultationEtudiantAsync(string userId)
    {
        var etudiant = await _db.Etudiants.FirstOrDefaultAsync(e => e.UserId == userId);
        if (etudiant == null) return new();

        var anneeActive = await _db.AnneesAcademiques.FirstOrDefaultAsync(a => a.EstActive);
        if (anneeActive == null) return new();

        var inscription = await _db.Inscriptions
            .Include(i => i.Classe)
            .FirstOrDefaultAsync(i => i.EtudiantId == etudiant.Id && i.AnneeAcademiqueId == anneeActive.Id);
        if (inscription == null) return new();

        var niveauId = inscription.Classe.NiveauId;

        // Chaîne: inscription active -> classe -> niveau -> programmes -> séances -> entrées validées
        // Double filtre: niveau d'inscription + statut validé. Séance et PH publiés.
        return await _db.EntreesCahiersTextes
            .Include(e => e.Seance).ThenInclude(s => s.ProgrammeHebdomadaire).ThenInclude(ph => ph.Programme).ThenInclude(p => p.Matiere)
            .Include(e => e.Seance).ThenInclude(s => s.Enseignant).ThenInclude(en => en.User)
            .Include(e => e.AuteurEnseignant).ThenInclude(a => a.User)
            .Where(e =>
                e.Statut == StatutEntreeCahier.Valide &&
                e.Seance.EstPublie &&
                e.Seance.ProgrammeHebdomadaire.EstPublie &&
                e.Seance.ProgrammeHebdomadaire.Programme.NiveauId == niveauId &&
                e.Seance.ProgrammeHebdomadaire.Programme.AnneeAcademiqueId == anneeActive.Id)
            .OrderByDescending(e => e.Seance.DateSeance)
            .ThenBy(e => e.Seance.HeureDebut)
            .ToListAsync();
    }

    public async Task<object> GetSuiviProgrammeAsync(int programmeId)
    {
        var seances = await _db.Seances
            .Include(s => s.EntreeCahier)
            .Where(s => s.ProgrammeHebdomadaire.ProgrammeId == programmeId && s.EstPublie)
            .ToListAsync();

        // SQLite: somme TimeSpan en mémoire
        var seancesValidees = seances.Where(s => s.EntreeCahier?.Statut == StatutEntreeCahier.Valide).ToList();
        var heuresRealisees = seancesValidees.Sum(s => (s.HeureFin - s.HeureDebut).TotalHours);
        var heuresPrevues = seances.Sum(s => (s.HeureFin - s.HeureDebut).TotalHours);

        return new
        {
            HeuresPrevues = heuresPrevues,
            HeuresRealisees = heuresRealisees,
            NbValidees = seancesValidees.Count,
            NbEnAttente = seances.Count(s => s.EntreeCahier?.Statut == StatutEntreeCahier.EnAttente),
            NbNonRemplies = seances.Count(s => s.EntreeCahier == null || s.EntreeCahier.Statut == StatutEntreeCahier.NonRempli),
            NbRetournees = seances.Count(s => s.EntreeCahier?.Statut == StatutEntreeCahier.Retourne)
        };
    }
}
