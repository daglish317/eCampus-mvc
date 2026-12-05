using eCampus.web.Data;
using eCampus.web.Models.ETextBook;
using Microsoft.EntityFrameworkCore;

namespace eCampus.web.Services.ETextBook;

public class ConsultationCahierService
{
    private readonly ApplicationDbContext _context;

    public ConsultationCahierService(ApplicationDbContext context)
    {
        _context = context;
    }

    // ---------- Consultation étudiante ----------

    // Cahiers validés des séances de la classe de l'étudiant, pour l'année en cours.
    // Double filtrage : son niveau d'inscription ET le statut Validé uniquement.
    public async Task<IReadOnlyList<LigneCahierEtudiant>> ListerCahiersEtudiantAsync(string applicationUserId)
    {
        var etudiantId = await _context.Etudiants.AsNoTracking()
            .Where(e => e.ApplicationUserId == applicationUserId)
            .Select(e => (int?)e.Id)
            .FirstOrDefaultAsync();

        if (etudiantId is null)
            return [];

        var anneeActiveId = await _context.AnneesAcademiques.AsNoTracking()
            .Where(a => a.EstActive)
            .Select(a => (int?)a.Id)
            .FirstOrDefaultAsync();

        if (anneeActiveId is null)
            return [];

        // Niveaux des classes où l'étudiant est inscrit cette année
        var niveauIds = await (
            from inscription in _context.Inscriptions.AsNoTracking()
            join classe in _context.Classes.AsNoTracking() on inscription.ClasseId equals classe.Id
            where inscription.EtudiantId == etudiantId
                  && inscription.AnneeAcademiqueId == anneeActiveId
            select classe.NiveauId
        ).Distinct().ToListAsync();

        if (niveauIds.Count == 0)
            return [];

        var lignes = await (
            from entree in _context.EntreesCahier.AsNoTracking()
            join seance in _context.Seances.AsNoTracking() on entree.SeanceId equals seance.Id
            join programme in _context.Programmes.AsNoTracking() on seance.ProgrammeId equals programme.Id
            join hebdomadaire in _context.ProgrammesHebdomadaires.AsNoTracking()
                on seance.ProgrammeHebdomadaireId equals hebdomadaire.Id
            where entree.Statut == StatutCahier.Valide
                  && seance.EstPubliee
                  && hebdomadaire.EstPubliee
                  && programme.AnneeAcademiqueId == anneeActiveId
                  && niveauIds.Contains(programme.NiveauId)
            orderby seance.Date
            select new LigneCahierEtudiant
            {
                EntreeCahierId = entree.Id,
                Matiere = programme.Matiere!.Libelle,
                DateSeance = seance.Date,
                HeureDebut = seance.HeureDebut,
                Duree = seance.Duree,
                Salle = seance.Salle,
                ContenuEnseigne = entree.ContenuEnseigne,
                ActivitesRealisees = entree.ActivitesRealisees,
                ActivitesPrevues = entree.ActivitesPrevues,
                EnseignantNom = entree.Enseignant!.ApplicationUser!.Nom ?? string.Empty,
                EnseignantPrenom = entree.Enseignant!.ApplicationUser!.Prenom ?? string.Empty
            }
        ).ToListAsync();

        // SQLite ne sait pas trier un TimeSpan : tri complémentaire en mémoire
        return lignes.OrderBy(l => l.DateSeance).ThenBy(l => l.HeureDebut).ToList();
    }

    // ---------- Consultation responsable ----------

    public async Task<IReadOnlyList<LigneAnneeAcademique>> ListerAnneesAcademiquesAsync()
    {
        return await _context.AnneesAcademiques.AsNoTracking()
            .OrderByDescending(a => a.DateDebut)
            .Select(a => new LigneAnneeAcademique
            {
                AnneeAcademiqueId = a.Id,
                Libelle = a.Libelle,
                EstActive = a.EstActive
            })
            .ToListAsync();
    }

    public async Task<IReadOnlyList<LigneProgramme>> ListerProgrammesAsync(int? anneeAcademiqueId = null)
    {
        return await _context.Programmes.AsNoTracking()
            .Where(p => anneeAcademiqueId == null || p.AnneeAcademiqueId == anneeAcademiqueId)
            .OrderBy(p => p.Matiere!.Libelle)
            .ThenBy(p => p.Niveau!.Libelle)
            .Select(p => new LigneProgramme
            {
                ProgrammeId = p.Id,
                Matiere = p.Matiere!.Libelle,
                CodeMatiere = p.Matiere!.Code,
                Niveau = p.Niveau!.Libelle,
                Semestre = p.Semestre!.Libelle,
                AnneeAcademique = p.AnneeAcademique!.Libelle,
                EstActif = p.EstActif
            })
            .ToListAsync();
    }

    public async Task<LigneProgramme?> ObtenirProgrammeAsync(int programmeId)
    {
        return await _context.Programmes.AsNoTracking()
            .Where(p => p.Id == programmeId)
            .Select(p => new LigneProgramme
            {
                ProgrammeId = p.Id,
                Matiere = p.Matiere!.Libelle,
                CodeMatiere = p.Matiere!.Code,
                Niveau = p.Niveau!.Libelle,
                Semestre = p.Semestre!.Libelle,
                AnneeAcademique = p.AnneeAcademique!.Libelle,
                EstActif = p.EstActif
            })
            .FirstOrDefaultAsync();
    }

    public async Task<IReadOnlyList<LigneSeanceCahier>> ListerSeancesDuProgrammeAsync(int programmeId)
    {
        var lignes = await (
            from seance in _context.Seances.AsNoTracking()
            where seance.ProgrammeId == programmeId
            join entree in _context.EntreesCahier.AsNoTracking()
                on seance.Id equals entree.SeanceId into jointure
            from entree in jointure.DefaultIfEmpty()
            orderby seance.Date
            select new LigneSeanceCahier
            {
                SeanceId = seance.Id,
                ProgrammeId = seance.ProgrammeId,
                Matiere = seance.Programme!.Matiere!.Libelle,
                Date = seance.Date,
                HeureDebut = seance.HeureDebut,
                Duree = seance.Duree,
                Salle = seance.Salle,
                EntreeCahierId = entree == null ? (int?)null : entree.Id,
                Statut = entree == null ? StatutCahier.NonRempli : entree.Statut
            }
        ).ToListAsync();

        return lignes.OrderBy(l => l.Date).ThenBy(l => l.HeureDebut).ToList();
    }

    public async Task<IReadOnlyList<LigneSeanceCahier>> ListerSeancesEnseignantAsync(string applicationUserId)
    {
        var lignes = await (
            from seance in _context.Seances.AsNoTracking()
            join enseignant in _context.Enseignants.AsNoTracking()
                on seance.EnseignantId equals enseignant.Id
            where enseignant.ApplicationUserId == applicationUserId
            join hebdomadaire in _context.ProgrammesHebdomadaires.AsNoTracking()
                on seance.ProgrammeHebdomadaireId equals hebdomadaire.Id
            where seance.EstPubliee && hebdomadaire.EstPubliee
            join entree in _context.EntreesCahier.AsNoTracking()
                on seance.Id equals entree.SeanceId into jointure
            from entree in jointure.DefaultIfEmpty()
            orderby seance.Date
            select new LigneSeanceCahier
            {
                SeanceId = seance.Id,
                ProgrammeId = seance.ProgrammeId,
                Matiere = seance.Programme!.Matiere!.Libelle,
                Date = seance.Date,
                HeureDebut = seance.HeureDebut,
                Duree = seance.Duree,
                Salle = seance.Salle,
                EntreeCahierId = entree == null ? (int?)null : entree.Id,
                Statut = entree == null ? StatutCahier.NonRempli : entree.Statut
            }
        ).ToListAsync();

        return lignes.OrderBy(l => l.Date).ThenBy(l => l.HeureDebut).ToList();
    }

    public async Task<IReadOnlyList<LigneEntreeEnAttente>> ListerEntreesEnAttenteAsync()
    {
        return await _context.EntreesCahier.AsNoTracking()
            .Where(e => e.Statut == StatutCahier.EnAttente)
            .OrderBy(e => e.DateSoumission)
            .Select(e => new LigneEntreeEnAttente
            {
                EntreeCahierId = e.Id,
                SeanceId = e.SeanceId,
                DateSeance = e.Seance!.Date,
                Matiere = e.Seance!.Programme!.Matiere!.Libelle,
                Niveau = e.Seance!.Programme!.Niveau!.Libelle,
                EnseignantNom = e.Enseignant!.ApplicationUser!.Nom ?? string.Empty,
                EnseignantPrenom = e.Enseignant!.ApplicationUser!.Prenom ?? string.Empty,
                DateSoumission = e.DateSoumission
            })
            .ToListAsync();
    }

    public async Task<DetailEntreeCahier?> ObtenirDetailAsync(int entreeId)
    {
        var entree = await _context.EntreesCahier.AsNoTracking()
            .Where(e => e.Id == entreeId)
            .Select(e => new DetailEntreeCahier
            {
                EntreeCahierId = e.Id,
                SeanceId = e.SeanceId,
                DateSeance = e.Seance!.Date,
                ContenuEnseigne = e.ContenuEnseigne,
                ActivitesRealisees = e.ActivitesRealisees,
                ActivitesPrevues = e.ActivitesPrevues,
                Statut = e.Statut,
                DateSoumission = e.DateSoumission
            })
            .FirstOrDefaultAsync();

        if (entree is null)
            return null;

        var decisions = await _context.DecisionsCahier.AsNoTracking()
            .Where(d => d.EntreeCahierId == entreeId)
            .OrderBy(d => d.DateDecision)
            .Select(d => new LigneDecision
            {
                Decision = d.Decision,
                Commentaire = d.Commentaire,
                DateDecision = d.DateDecision,
                AuteurNom = d.ApplicationUser!.Nom ?? string.Empty,
                AuteurPrenom = d.ApplicationUser!.Prenom ?? string.Empty
            })
            .ToListAsync();

        return entree with { Decisions = decisions };
    }

    public async Task<SuiviHeures> CalculerSuiviAsync(int programmeId)
    {
        var seances = await _context.Seances.AsNoTracking()
            .Where(s => s.ProgrammeId == programmeId)
            .Select(s => new { s.Id, s.Duree })
            .ToListAsync();

        var etats = await (
            from entree in _context.EntreesCahier.AsNoTracking()
            join seance in _context.Seances.AsNoTracking() on entree.SeanceId equals seance.Id
            where seance.ProgrammeId == programmeId
            select new { entree.SeanceId, entree.Statut }
        ).ToListAsync();

        var validees = etats.Where(e => e.Statut == StatutCahier.Valide).Select(e => e.SeanceId).ToHashSet();
        var enAttente = etats.Where(e => e.Statut == StatutCahier.EnAttente).Select(e => e.SeanceId).ToHashSet();
        var remplies = etats.Select(e => e.SeanceId).ToHashSet();

        return new SuiviHeures
        {
            NombreSeances = seances.Count,
            NombreValidees = validees.Count,
            NombreEnAttente = enAttente.Count,
            NombreNonRemplies = seances.Count(s => !remplies.Contains(s.Id)),
            HeuresPrevues = TimeSpan.FromTicks(seances.Sum(s => s.Duree.Ticks)),
            HeuresRealisees = TimeSpan.FromTicks(seances.Where(s => validees.Contains(s.Id)).Sum(s => s.Duree.Ticks))
        };
    }
}