using eCampus.web.Common;
using eCampus.web.Data;
using eCampus.web.Models.EAcademie;
using eCampus.web.Models.EPresence;
using Microsoft.EntityFrameworkCore;

namespace eCampus.web.Services.EPresence;

// Une ligne de la feuille d'appel : un étudiant et son statut (null = pas encore renseigné)
public record LigneFeuilleAppel(
    int EtudiantId, string Matricule, string Nom, string Prenom,
    StatutPresence? Statut, string? Motif);

public record FeuilleAppel(
    int AppelId, int SeanceId, bool EstCloture, IReadOnlyList<LigneFeuilleAppel> Lignes);

// Saisie envoyée par l'enseignant pour un étudiant
public record SaisiePresence(int EtudiantId, StatutPresence Statut, string? Motif = null);

public class AppelService
{
    private const int LongueurMaxMotif = 500;

    private readonly ApplicationDbContext _context;

    public AppelService(ApplicationDbContext context)
    {
        _context = context;
    }

    // Ouvre l'appel d'une séance, en le créant s'il n'existe pas encore.
    public async Task<Resultat<AppelSeance>> OuvrirAsync(int seanceId, string applicationUserId)
    {
        var enseignant = await TrouverEnseignantAsync(applicationUserId);
        if (enseignant is null)
            return Resultat<AppelSeance>.Echec("Aucun enseignant n'est associé à ce compte.");

        var seance = await _context.Seances
            .Include(s => s.Programme)
            .FirstOrDefaultAsync(s => s.Id == seanceId);
        if (seance is null)
            return Resultat<AppelSeance>.Echec("La séance est introuvable.");

        // RG11.2 : seul l'enseignant de la séance fait l'appel
        if (seance.EnseignantId != enseignant.Id)
            return Resultat<AppelSeance>.Echec("Vous n'êtes pas l'enseignant de cette séance.");

        // RG11.3 : l'enseignant doit être affecté au programme à la date de la séance
        if (!await EstAffecteAsync(enseignant.Id, seance.ProgrammeId, seance.Date))
            return Resultat<AppelSeance>.Echec("Vous n'êtes pas affecté à ce programme pour cette date.");

        // RG11.4 : la séance doit être publiée dans le programme hebdomadaire
        if (!seance.EstPubliee)
            return Resultat<AppelSeance>.Echec("La séance n'est pas publiée : l'appel est impossible.");

        // RG11.5 : on ne fait pas l'appel d'une séance future
        if (seance.Date.Date > DateTime.UtcNow.Date)
            return Resultat<AppelSeance>.Echec("L'appel ne peut pas être fait avant le jour de la séance.");

        var appel = await _context.AppelsSeance.FirstOrDefaultAsync(a => a.SeanceId == seanceId);
        if (appel != null)
            return Resultat<AppelSeance>.Ok(appel);

        // RG11.6 : il faut au moins un étudiant inscrit pour faire l'appel
        var effectif = await EtudiantsAttendus(seance.Programme!).CountAsync();
        if (effectif == 0)
            return Resultat<AppelSeance>.Echec("Aucun étudiant n'est inscrit à ce programme.");

        appel = new AppelSeance
        {
            SeanceId = seanceId,
            EnseignantId = enseignant.Id
        };
        _context.AppelsSeance.Add(appel);

        try
        {
            await _context.SaveChangesAsync();
            return Resultat<AppelSeance>.Ok(appel);
        }
        catch (DbUpdateException)
        {
            // RG11.1 : l'index unique a refusé un doublon créé par un appel simultané
            _context.Entry(appel).State = EntityState.Detached;

            appel = await _context.AppelsSeance.FirstOrDefaultAsync(a => a.SeanceId == seanceId);
            return appel != null
                ? Resultat<AppelSeance>.Ok(appel)
                : Resultat<AppelSeance>.Echec("La création de l'appel a échoué.");
        }
    }

    // Retourne la liste des étudiants attendus avec leur statut actuel (affichage de la feuille d'appel)
    public async Task<Resultat<FeuilleAppel>> ObtenirFeuilleAsync(int appelId, string applicationUserId)
    {
        var controle = await ChargerAppelDeLEnseignantAsync(appelId, applicationUserId);
        if (!controle.Succes)
            return Resultat<FeuilleAppel>.Echec(controle.Erreurs);

        var appel = controle.Valeur!;

        var etudiants = await EtudiantsAttendus(appel.Seance!.Programme!).ToListAsync();
        var presences = await _context.Presences
            .Where(p => p.AppelSeanceId == appel.Id)
            .ToDictionaryAsync(p => p.EtudiantId);

        var lignes = etudiants
            .Select(e =>
            {
                presences.TryGetValue(e.Id, out var presence);
                return new LigneFeuilleAppel(
                    e.Id, e.Matricule, e.Nom, e.Prenom,
                    presence?.Statut, presence?.Motif);
            })
            .ToList();

        return Resultat<FeuilleAppel>.Ok(new FeuilleAppel(appel.Id, appel.SeanceId, appel.EstCloture, lignes));
    }

    // Enregistre (ou corrige) les présences saisies. Peut être appelé plusieurs fois avant la clôture.
    public async Task<Resultat> EnregistrerAsync(
        int appelId, string applicationUserId, IEnumerable<SaisiePresence> saisies)
    {
        var controle = await ChargerAppelDeLEnseignantAsync(appelId, applicationUserId);
        if (!controle.Succes)
            return Resultat.Echec(controle.Erreurs);

        var appel = controle.Valeur!;

        // RG11.8 : un appel clôturé est figé
        if (appel.EstCloture)
            return Resultat.Echec("L'appel est clôturé : il ne peut plus être modifié.");

        var liste = saisies?.ToList() ?? [];
        if (liste.Count == 0)
            return Resultat.Echec("Aucune présence à enregistrer.");

        // Chaque étudiant ne peut apparaître qu'une fois dans la saisie (RG11.9)
        if (liste.Select(s => s.EtudiantId).Distinct().Count() != liste.Count)
            return Resultat.Echec("Un étudiant apparaît plusieurs fois dans la saisie.");

        if (liste.Any(s => !Enum.IsDefined(s.Statut)))
            return Resultat.Echec("Un statut de présence est invalide.");

        if (liste.Any(s => s.Motif is not null && s.Motif.Trim().Length > LongueurMaxMotif))
            return Resultat.Echec($"Le motif ne doit pas dépasser {LongueurMaxMotif} caractères.");

        // RG11.7 : on ne peut saisir que des étudiants inscrits à ce programme
        var idsAttendus = await EtudiantsAttendus(appel.Seance!.Programme!)
            .Select(e => e.Id)
            .ToListAsync();
        if (liste.Any(s => !idsAttendus.Contains(s.EtudiantId)))
            return Resultat.Echec("Un étudiant de la saisie n'est pas inscrit à ce programme.");

        var existantes = await _context.Presences
            .Where(p => p.AppelSeanceId == appel.Id)
            .ToDictionaryAsync(p => p.EtudiantId);

        var maintenant = DateTime.UtcNow;
        foreach (var saisie in liste)
        {
            // RG11.6 : le motif n'a de sens que pour une absence
            var motif = saisie.Statut == StatutPresence.Absent && !string.IsNullOrWhiteSpace(saisie.Motif)
                ? saisie.Motif.Trim()
                : null;

            if (existantes.TryGetValue(saisie.EtudiantId, out var presence))
            {
                presence.Statut = saisie.Statut;
                presence.Motif = motif;
                presence.DateEnregistrement = maintenant;
            }
            else
            {
                _context.Presences.Add(new Presence
                {
                    AppelSeanceId = appel.Id,
                    EtudiantId = saisie.EtudiantId,
                    Statut = saisie.Statut,
                    Motif = motif,
                    DateEnregistrement = maintenant
                });
            }
        }

        await _context.SaveChangesAsync();
        return Resultat.Ok();
    }

    // Clôture l'appel : tous les étudiants doivent avoir un statut
    public async Task<Resultat> CloturerAsync(int appelId, string applicationUserId)
    {
        var controle = await ChargerAppelDeLEnseignantAsync(appelId, applicationUserId);
        if (!controle.Succes)
            return Resultat.Echec(controle.Erreurs);

        var appel = controle.Valeur!;

        if (appel.EstCloture)
            return Resultat.Echec("L'appel est déjà clôturé.");

        // RG11.10 : l'appel doit être complet avant la clôture
        var idsAttendus = await EtudiantsAttendus(appel.Seance!.Programme!)
            .Select(e => e.Id)
            .ToListAsync();
        var idsRenseignes = await _context.Presences
            .Where(p => p.AppelSeanceId == appel.Id)
            .Select(p => p.EtudiantId)
            .ToListAsync();

        var manquants = idsAttendus.Except(idsRenseignes).Count();
        if (manquants > 0)
            return Resultat.Echec($"L'appel est incomplet : {manquants} étudiant(s) sans statut.");

        appel.EstCloture = true;
        appel.DateCloture = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return Resultat.Ok();
    }

    // --- Contrôles et requêtes internes ---

    // Charge l'appel avec sa séance et son programme, et vérifie que l'utilisateur en est l'auteur
    private async Task<Resultat<AppelSeance>> ChargerAppelDeLEnseignantAsync(int appelId, string applicationUserId)
    {
        var appel = await _context.AppelsSeance
            .Include(a => a.Seance!)
                .ThenInclude(s => s.Programme)
            .FirstOrDefaultAsync(a => a.Id == appelId);
        if (appel is null)
            return Resultat<AppelSeance>.Echec("L'appel est introuvable.");

        var enseignant = await TrouverEnseignantAsync(applicationUserId);
        if (enseignant is null)
            return Resultat<AppelSeance>.Echec("Aucun enseignant n'est associé à ce compte.");

        if (appel.EnseignantId != enseignant.Id)
            return Resultat<AppelSeance>.Echec("Vous n'êtes pas l'auteur de cet appel.");

        return Resultat<AppelSeance>.Ok(appel);
    }

    // Étudiants attendus à une séance : inscrits, pour l'année du programme, dans une classe de son niveau
    internal IQueryable<Etudiant> EtudiantsAttendus(Programme programme)
    {
        var anneeId = programme.AnneeAcademiqueId;
        var niveauId = programme.NiveauId;

        return _context.Etudiants
            .Where(e => e.Inscriptions.Any(i =>
                i.AnneeAcademiqueId == anneeId && i.Classe!.NiveauId == niveauId))
            .OrderBy(e => e.Nom)
            .ThenBy(e => e.Prenom);
    }

    private async Task<Enseignant?> TrouverEnseignantAsync(string applicationUserId)
        => await _context.Enseignants.FirstOrDefaultAsync(e => e.ApplicationUserId == applicationUserId);

    private async Task<bool> EstAffecteAsync(int enseignantId, int programmeId, DateTime dateSeance)
        => await _context.Affectations.AnyAsync(a =>
            a.EnseignantId == enseignantId &&
            a.ProgrammeId == programmeId &&
            a.DateDebut <= dateSeance &&
            (a.DateFin == null || a.DateFin >= dateSeance));
}
