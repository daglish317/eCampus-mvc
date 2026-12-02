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

        // Liste toutes les séances d'un programme, même celles sans cahier rempli.
    // Jointure gauche : une séance sans entrée apparaît avec le statut NonRempli.
    public async Task<IReadOnlyList<LigneSeanceCahier>> ListerSeancesDuProgrammeAsync(int programmeId)
    {
        // Tri par date en SQL. SQLite ne sait pas trier sur un TimeSpan.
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
                Date = seance.Date,
                HeureDebut = seance.HeureDebut,
                Duree = seance.Duree,
                Salle = seance.Salle,
                EntreeCahierId = entree == null ? (int?)null : entree.Id,
                Statut = entree == null ? StatutCahier.NonRempli : entree.Statut
            }
        ).ToListAsync();

        // Tri complémentaire par heure en mémoire
        return lignes
            .OrderBy(l => l.Date)
            .ThenBy(l => l.HeureDebut)
            .ToList();
    }

    // File de travail du responsable pédagogique : uniquement les entrées soumises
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

    // Détail d'une entrée avec l'historique complet de ses décisions (RG10.7)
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

    // EF08 : heures prévues (toutes les séances) contre heures réalisées (cahiers validés)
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

        // Les TimeSpan sont stockés en texte par SQLite : la somme se fait en mémoire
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