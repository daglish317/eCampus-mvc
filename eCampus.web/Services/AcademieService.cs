using eCampus.web.Common;
using eCampus.web.Data;
using eCampus.web.Models;
using Microsoft.EntityFrameworkCore;

namespace eCampus.web.Services;

public interface IAcademieService
{
    Task<List<AnneeAcademique>> GetAnneesAsync();
    Task<AnneeAcademique?> GetAnneeActiveAsync();
    Task<ServiceResult> CreateAnneeAsync(AnneeAcademique a);
    Task<ServiceResult> SetAnneeActiveAsync(int id);

    Task<List<Niveau>> GetNiveauxAsync();
    Task<ServiceResult> CreateNiveauAsync(string libelle);
    Task<List<Classe>> GetClassesAsync();
    Task<ServiceResult> CreateClasseAsync(string libelle, int niveauId);

    Task<List<Matiere>> GetMatieresAsync();
    Task<ServiceResult> CreateMatiereAsync(string code, string libelle);

    Task<List<Semestre>> GetSemestresAsync(int? anneeId = null);
    Task<ServiceResult> CreateSemestreAsync(string libelle, int anneeId);

    Task<List<Programme>> GetProgrammesAsync(int? anneeId = null);
    Task<ServiceResult> CreateProgrammeAsync(int matiereId, int niveauId, int semestreId, int anneeId, string? code);

    Task<List<Inscription>> GetInscriptionsAsync(int? anneeId = null);
    Task<ServiceResult> InscrireEtudiantAsync(int etudiantId, int classeId, int anneeId);

    Task<List<AffectationEnseignant>> GetAffectationsAsync(int? programmeId = null);
    Task<ServiceResult> AffecterEnseignantAsync(int enseignantId, int programmeId, DateOnly dateDebut);
    Task<ServiceResult> CloturerAffectationAsync(int affectationId, DateOnly dateFin);

    Task<List<ProgrammeHebdomadaire>> GetProgrammesHebdoAsync(int? programmeId = null);
    Task<ServiceResult> CreateProgrammeHebdoAsync(int programmeId, DateOnly debut, DateOnly fin);
    Task<ServiceResult> PublierProgrammeHebdoAsync(int id, string userId);

    Task<List<Seance>> GetSeancesAsync(int? programmeHebdoId = null);
    Task<List<Seance>> GetSeancesForEnseignantAsync(int enseignantId);
    Task<ServiceResult> CreateSeanceAsync(int programmeHebdoId, DateOnly date, TimeOnly debut, TimeOnly fin, string salle, int enseignantId);
    Task<ServiceResult> PublierSeanceAsync(int id, string userId);

    Task<List<Etudiant>> GetEtudiantsAsync();
    Task<List<Enseignant>> GetEnseignantsAsync();
}

public class AcademieService : IAcademieService
{
    private readonly ApplicationDbContext _db;
    public AcademieService(ApplicationDbContext db) => _db = db;

    public Task<List<AnneeAcademique>> GetAnneesAsync() =>
        _db.AnneesAcademiques.OrderByDescending(a => a.DateDebut).ToListAsync();

    public Task<AnneeAcademique?> GetAnneeActiveAsync() =>
        _db.AnneesAcademiques.FirstOrDefaultAsync(a => a.EstActive);

    public async Task<ServiceResult> CreateAnneeAsync(AnneeAcademique a)
    {
        if (string.IsNullOrWhiteSpace(a.Libelle)) return new(false, "Libellé obligatoire.");
        if (a.DateFin < a.DateDebut) return new(false, "Dates invalides.");
        if (a.EstActive && await _db.AnneesAcademiques.AnyAsync(x => x.EstActive))
            return new(false, "Une année académique active existe déjà.");
        _db.AnneesAcademiques.Add(a);
        await _db.SaveChangesAsync();
        return new(true);
    }

    public async Task<ServiceResult> SetAnneeActiveAsync(int id)
    {
        var target = await _db.AnneesAcademiques.FindAsync(id);
        if (target == null) return new(false, "Année introuvable.");
        var others = await _db.AnneesAcademiques.Where(a => a.EstActive && a.Id != id).ToListAsync();
        foreach (var o in others) o.EstActive = false;
        target.EstActive = true;
        await _db.SaveChangesAsync();
        return new(true);
    }

    public Task<List<Niveau>> GetNiveauxAsync() => _db.Niveaux.OrderBy(n => n.Libelle).ToListAsync();
    public async Task<ServiceResult> CreateNiveauAsync(string libelle)
    {
        if (string.IsNullOrWhiteSpace(libelle)) return new(false, "Libellé obligatoire.");
        _db.Niveaux.Add(new Niveau { Libelle = libelle.Trim() });
        await _db.SaveChangesAsync();
        return new(true);
    }

    public Task<List<Classe>> GetClassesAsync() =>
        _db.Classes.Include(c => c.Niveau).OrderBy(c => c.Niveau.Libelle).ThenBy(c => c.Libelle).ToListAsync();

    public async Task<ServiceResult> CreateClasseAsync(string libelle, int niveauId)
    {
        if (string.IsNullOrWhiteSpace(libelle)) return new(false, "Libellé obligatoire.");
        if (!await _db.Niveaux.AnyAsync(n => n.Id == niveauId)) return new(false, "Niveau introuvable.");
        _db.Classes.Add(new Classe { Libelle = libelle.Trim(), NiveauId = niveauId });
        await _db.SaveChangesAsync();
        return new(true);
    }

    public Task<List<Matiere>> GetMatieresAsync() => _db.Matieres.OrderBy(m => m.Code).ToListAsync();
    public async Task<ServiceResult> CreateMatiereAsync(string code, string libelle)
    {
        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(libelle)) return new(false, "Code et libellé obligatoires.");
        _db.Matieres.Add(new Matiere { Code = code.Trim(), Libelle = libelle.Trim() });
        await _db.SaveChangesAsync();
        return new(true);
    }

    public Task<List<Semestre>> GetSemestresAsync(int? anneeId = null)
    {
        var q = _db.Semestres.Include(s => s.AnneeAcademique).AsQueryable();
        if (anneeId.HasValue) q = q.Where(s => s.AnneeAcademiqueId == anneeId.Value);
        return q.OrderBy(s => s.AnneeAcademique.Libelle).ThenBy(s => s.Libelle).ToListAsync();
    }

    public async Task<ServiceResult> CreateSemestreAsync(string libelle, int anneeId)
    {
        if (string.IsNullOrWhiteSpace(libelle)) return new(false, "Libellé obligatoire.");
        if (!await _db.AnneesAcademiques.AnyAsync(a => a.Id == anneeId)) return new(false, "Année introuvable.");
        _db.Semestres.Add(new Semestre { Libelle = libelle.Trim(), AnneeAcademiqueId = anneeId });
        await _db.SaveChangesAsync();
        return new(true);
    }

    public Task<List<Programme>> GetProgrammesAsync(int? anneeId = null)
    {
        var q = _db.Programmes
            .Include(p => p.Matiere).Include(p => p.Niveau).Include(p => p.Semestre).Include(p => p.AnneeAcademique)
            .AsQueryable();
        if (anneeId.HasValue) q = q.Where(p => p.AnneeAcademiqueId == anneeId.Value);
        return q.OrderByDescending(p => p.AnneeAcademique.DateDebut).ThenBy(p => p.Niveau.Libelle).ThenBy(p => p.Matiere.Code).ToListAsync();
    }

    public async Task<ServiceResult> CreateProgrammeAsync(int matiereId, int niveauId, int semestreId, int anneeId, string? code)
    {
        var semestre = await _db.Semestres.FindAsync(semestreId);
        if (semestre == null || semestre.AnneeAcademiqueId != anneeId) return new(false, "Semestre/année incohérents.");
        bool exists = await _db.Programmes.AnyAsync(p => p.MatiereId == matiereId && p.NiveauId == niveauId && p.SemestreId == semestreId && p.AnneeAcademiqueId == anneeId);
        if (exists) return new(false, "Ce programme existe déjà.");
        _db.Programmes.Add(new Programme { MatiereId = matiereId, NiveauId = niveauId, SemestreId = semestreId, AnneeAcademiqueId = anneeId, Code = code?.Trim() });
        await _db.SaveChangesAsync();
        return new(true);
    }

    public Task<List<Inscription>> GetInscriptionsAsync(int? anneeId = null)
    {
        var q = _db.Inscriptions.Include(i => i.Etudiant).ThenInclude(e => e.User)
            .Include(i => i.Classe).ThenInclude(c => c.Niveau)
            .Include(i => i.AnneeAcademique).AsQueryable();
        if (anneeId.HasValue) q = q.Where(i => i.AnneeAcademiqueId == anneeId.Value);
        return q.OrderBy(i => i.Etudiant.User.Nom).ThenBy(i => i.Etudiant.User.Prenom).ToListAsync();
    }

    public async Task<ServiceResult> InscrireEtudiantAsync(int etudiantId, int classeId, int anneeId)
    {
        if (!await _db.Etudiants.AnyAsync(e => e.Id == etudiantId)) return new(false, "Étudiant introuvable.");
        if (!await _db.Classes.AnyAsync(c => c.Id == classeId)) return new(false, "Classe introuvable.");
        if (!await _db.AnneesAcademiques.AnyAsync(a => a.Id == anneeId)) return new(false, "Année introuvable.");
        bool exists = await _db.Inscriptions.AnyAsync(i => i.EtudiantId == etudiantId && i.AnneeAcademiqueId == anneeId);
        if (exists) return new(false, "L'étudiant est déjà inscrit pour cette année académique.");
        _db.Inscriptions.Add(new Inscription { EtudiantId = etudiantId, ClasseId = classeId, AnneeAcademiqueId = anneeId });
        await _db.SaveChangesAsync();
        return new(true);
    }

    public Task<List<AffectationEnseignant>> GetAffectationsAsync(int? programmeId = null)
    {
        var q = _db.AffectationsEnseignants
            .Include(a => a.Enseignant).ThenInclude(e => e.User)
            .Include(a => a.Programme).ThenInclude(p => p.Matiere)
            .Include(a => a.Programme).ThenInclude(p => p.Niveau)
            .AsQueryable();
        if (programmeId.HasValue) q = q.Where(a => a.ProgrammeId == programmeId.Value);
        return q.OrderByDescending(a => a.DateDebut).ToListAsync();
    }

    public async Task<ServiceResult> AffecterEnseignantAsync(int enseignantId, int programmeId, DateOnly dateDebut)
    {
        if (!await _db.Enseignants.AnyAsync(e => e.Id == enseignantId)) return new(false, "Enseignant introuvable.");
        if (!await _db.Programmes.AnyAsync(p => p.Id == programmeId)) return new(false, "Programme introuvable.");
        // Pas deux affectations actives sur le même programme pour le même enseignant
        bool activeExists = await _db.AffectationsEnseignants.AnyAsync(a =>
            a.EnseignantId == enseignantId && a.ProgrammeId == programmeId && a.DateFin == null);
        if (activeExists) return new(false, "Cet enseignant a déjà une affectation active sur ce programme.");
        _db.AffectationsEnseignants.Add(new AffectationEnseignant { EnseignantId = enseignantId, ProgrammeId = programmeId, DateDebut = dateDebut });
        await _db.SaveChangesAsync();
        return new(true);
    }

    public async Task<ServiceResult> CloturerAffectationAsync(int affectationId, DateOnly dateFin)
    {
        var aff = await _db.AffectationsEnseignants.FindAsync(affectationId);
        if (aff == null) return new(false, "Affectation introuvable.");
        if (aff.DateFin != null) return new(false, "Affectation déjà clôturée.");
        if (dateFin < aff.DateDebut) return new(false, "La date de fin doit être >= date de début.");
        aff.DateFin = dateFin; // clôture par date de fin, jamais suppression
        await _db.SaveChangesAsync();
        return new(true);
    }

    public Task<List<ProgrammeHebdomadaire>> GetProgrammesHebdoAsync(int? programmeId = null)
    {
        var q = _db.ProgrammesHebdomadaires.Include(p => p.Programme).ThenInclude(pr => pr.Matiere)
            .Include(p => p.Programme).ThenInclude(pr => pr.Niveau).AsQueryable();
        if (programmeId.HasValue) q = q.Where(p => p.ProgrammeId == programmeId.Value);
        return q.OrderByDescending(p => p.SemaineDebut).ToListAsync();
    }

    public async Task<ServiceResult> CreateProgrammeHebdoAsync(int programmeId, DateOnly debut, DateOnly fin)
    {
        if (fin < debut) return new(false, "Période invalide.");
        if (!await _db.Programmes.AnyAsync(p => p.Id == programmeId)) return new(false, "Programme introuvable.");
        _db.ProgrammesHebdomadaires.Add(new ProgrammeHebdomadaire { ProgrammeId = programmeId, SemaineDebut = debut, SemaineFin = fin });
        await _db.SaveChangesAsync();
        return new(true);
    }

    public async Task<ServiceResult> PublierProgrammeHebdoAsync(int id, string userId)
    {
        var ph = await _db.ProgrammesHebdomadaires.FindAsync(id);
        if (ph == null) return new(false, "Programme hebdomadaire introuvable.");
        if (ph.EstPublie) return new(false, "Déjà publié.");
        ph.EstPublie = true;
        ph.PublieLeUtc = DateTime.UtcNow;
        ph.PublieParUserId = userId;
        await _db.SaveChangesAsync();
        return new(true);
    }

    public Task<List<Seance>> GetSeancesAsync(int? programmeHebdoId = null)
    {
        var q = _db.Seances
            .Include(s => s.ProgrammeHebdomadaire).ThenInclude(ph => ph.Programme).ThenInclude(p => p.Matiere)
            .Include(s => s.ProgrammeHebdomadaire).ThenInclude(ph => ph.Programme).ThenInclude(p => p.Niveau)
            .Include(s => s.Enseignant).ThenInclude(e => e.User)
            .AsQueryable();
        if (programmeHebdoId.HasValue) q = q.Where(s => s.ProgrammeHebdomadaireId == programmeHebdoId.Value);
        return q.OrderBy(s => s.DateSeance).ThenBy(s => s.HeureDebut).ToListAsync();
    }

    public Task<List<Seance>> GetSeancesForEnseignantAsync(int enseignantId)
    {
        return _db.Seances
            .Include(s => s.ProgrammeHebdomadaire).ThenInclude(ph => ph.Programme).ThenInclude(p => p.Matiere)
            .Include(s => s.ProgrammeHebdomadaire).ThenInclude(ph => ph.Programme).ThenInclude(p => p.Niveau)
            .Include(s => s.Enseignant).ThenInclude(e => e.User)
            .Where(s => s.EnseignantId == enseignantId && s.EstPublie && s.ProgrammeHebdomadaire.EstPublie)
            .OrderBy(s => s.DateSeance).ThenBy(s => s.HeureDebut)
            .ToListAsync();
    }

    public async Task<ServiceResult> CreateSeanceAsync(int programmeHebdoId, DateOnly date, TimeOnly debut, TimeOnly fin, string salle, int enseignantId)
    {
        var ph = await _db.ProgrammesHebdomadaires.Include(p => p.Programme).FirstOrDefaultAsync(p => p.Id == programmeHebdoId);
        if (ph == null) return new(false, "Programme hebdomadaire introuvable.");
        if (fin <= debut) return new(false, "Horaire invalide.");
        if (string.IsNullOrWhiteSpace(salle)) return new(false, "Salle obligatoire.");
        if (!await _db.Enseignants.AnyAsync(e => e.Id == enseignantId)) return new(false, "Enseignant introuvable.");

        // vérifier affectation active à la date
        bool affecte = await _db.AffectationsEnseignants.AnyAsync(a =>
            a.EnseignantId == enseignantId && a.ProgrammeId == ph.ProgrammeId
            && a.DateDebut <= date && (a.DateFin == null || a.DateFin >= date));
        if (!affecte) return new(false, "L'enseignant n'est pas affecté à ce programme à la date de la séance.");

        _db.Seances.Add(new Seance
        {
            ProgrammeHebdomadaireId = programmeHebdoId,
            DateSeance = date,
            HeureDebut = debut,
            HeureFin = fin,
            Salle = salle.Trim(),
            EnseignantId = enseignantId
        });
        await _db.SaveChangesAsync();
        return new(true);
    }

    public async Task<ServiceResult> PublierSeanceAsync(int id, string userId)
    {
        var s = await _db.Seances.Include(x => x.ProgrammeHebdomadaire).FirstOrDefaultAsync(x => x.Id == id);
        if (s == null) return new(false, "Séance introuvable.");
        if (!s.ProgrammeHebdomadaire.EstPublie) return new(false, "Le programme hebdomadaire doit être publié avant la séance.");
        if (s.EstPublie) return new(false, "Séance déjà publiée.");
        s.EstPublie = true;
        s.PublieLeUtc = DateTime.UtcNow;
        s.PublieParUserId = userId;
        await _db.SaveChangesAsync();
        return new(true);
    }

    public Task<List<Etudiant>> GetEtudiantsAsync() =>
        _db.Etudiants.Include(e => e.User).OrderBy(e => e.User.Nom).ThenBy(e => e.User.Prenom).ToListAsync();

    public Task<List<Enseignant>> GetEnseignantsAsync() =>
        _db.Enseignants.Include(e => e.User).OrderBy(e => e.User.Nom).ThenBy(e => e.User.Prenom).ToListAsync();
}
