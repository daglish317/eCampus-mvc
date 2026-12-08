using eCampus.web.Common;
using eCampus.web.Data;
using eCampus.web.Models.EPresence;
using Microsoft.EntityFrameworkCore;

namespace eCampus.web.Services.EPresence;

// Tableau de bord d'une séance
public record TableauBordSeance(
    int SeanceId, bool AppelFait, bool AppelCloture,
    int Effectif, int Presents, int Absents, int NonRenseignes, double TauxPresence);

// Une absence d'un étudiant
public record LigneAbsence(
    DateTime Date, TimeSpan HeureDebut, TimeSpan Duree, string Matiere, string? Motif);

// Récapitulatif des absences d'un étudiant
public record RecapAbsencesEtudiant(
    string Matricule, string Nom, string Prenom,
    int SeancesAppelees, int NombreAbsences, IReadOnlyList<LigneAbsence> Absences);

// Consultation et tableaux de bord des absences (lecture seule)
public class SuiviAbsencesService
{
    private readonly ApplicationDbContext _context;
    private readonly AppelService _appelService;

    public SuiviAbsencesService(ApplicationDbContext context, AppelService appelService)
    {
        _context = context;
        _appelService = appelService;
    }

    // Tableau de bord d'une séance : effectif attendu, présents, absents, taux de présence
    public async Task<Resultat<TableauBordSeance>> TableauBordSeanceAsync(int seanceId)
    {
        var seance = await _context.Seances
            .Include(s => s.Programme)
            .FirstOrDefaultAsync(s => s.Id == seanceId);
        if (seance is null)
            return Resultat<TableauBordSeance>.Echec("La séance est introuvable.");

        var effectif = await _appelService.EtudiantsAttendus(seance.Programme!).CountAsync();

        var appel = await _context.AppelsSeance.FirstOrDefaultAsync(a => a.SeanceId == seanceId);
        if (appel is null)
        {
            return Resultat<TableauBordSeance>.Ok(new TableauBordSeance(
                seanceId, false, false, effectif, 0, 0, effectif, 0));
        }

        var presents = await _context.Presences
            .CountAsync(p => p.AppelSeanceId == appel.Id && p.Statut == StatutPresence.Present);
        var absents = await _context.Presences
            .CountAsync(p => p.AppelSeanceId == appel.Id && p.Statut == StatutPresence.Absent);

        var taux = effectif > 0 ? Math.Round(presents * 100.0 / effectif, 1) : 0;

        return Resultat<TableauBordSeance>.Ok(new TableauBordSeance(
            seanceId, true, appel.EstCloture, effectif, presents, absents,
            Math.Max(0, effectif - presents - absents), taux));
    }

    // Absences d'un étudiant (consultation interne et externe, identifié par son matricule).
    // Seuls les appels clôturés comptent : un appel en cours n'est pas encore officiel.
    public async Task<Resultat<RecapAbsencesEtudiant>> ConsulterParMatriculeAsync(
        string matricule, int? anneeAcademiqueId = null)
    {
        if (string.IsNullOrWhiteSpace(matricule))
            return Resultat<RecapAbsencesEtudiant>.Echec("Le matricule est obligatoire.");

        var matriculeNettoye = matricule.Trim();
        var etudiant = await _context.Etudiants.FirstOrDefaultAsync(e => e.Matricule == matriculeNettoye);
        if (etudiant is null)
            return Resultat<RecapAbsencesEtudiant>.Echec("Aucun étudiant ne correspond à ce matricule.");

        var requete = _context.Presences
            .Where(p => p.EtudiantId == etudiant.Id && p.AppelSeance!.EstCloture);

        if (anneeAcademiqueId.HasValue)
            requete = requete.Where(p =>
                p.AppelSeance!.Seance!.Programme!.AnneeAcademiqueId == anneeAcademiqueId.Value);

        var seancesAppelees = await requete.CountAsync();

        var absences = await requete
            .Where(p => p.Statut == StatutPresence.Absent)
            .Select(p => new
            {
                p.AppelSeance!.Seance!.Date,
                p.AppelSeance.Seance.HeureDebut,
                p.AppelSeance.Seance.Duree,
                Matiere = p.AppelSeance.Seance.Programme!.Matiere!.Libelle,
                p.Motif
            })
            .ToListAsync();

        var lignes = absences
            .OrderByDescending(a => a.Date)
            .ThenBy(a => a.HeureDebut)
            .Select(a => new LigneAbsence(a.Date, a.HeureDebut, a.Duree, a.Matiere, a.Motif))
            .ToList();

        return Resultat<RecapAbsencesEtudiant>.Ok(new RecapAbsencesEtudiant(
            etudiant.Matricule, etudiant.Nom, etudiant.Prenom,
            seancesAppelees, lignes.Count, lignes));
    }
}
