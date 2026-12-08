using eCampus.web.Common;
using eCampus.web.Data;
using eCampus.web.Models.EAcademie;
using eCampus.web.Models.ETextBook;
using Microsoft.EntityFrameworkCore;

namespace eCampus.web.Services.ETextBook;

public class EntreeCahierService
{
    private readonly ApplicationDbContext _context;
    private readonly CahierTexteService _cahierTexteService;

    public EntreeCahierService(ApplicationDbContext context, CahierTexteService cahierTexteService)
    {
        _context = context;
        _cahierTexteService = cahierTexteService;
    }

    // Ouvre l'entrée de cahier d'une séance, en la créant si elle n'existe pas encore.
    public async Task<Resultat<EntreeCahier>> ObtenirOuCreerAsync(int seanceId, string applicationUserId)
    {
        var enseignant = await TrouverEnseignantAsync(applicationUserId);
        if (enseignant is null)
            return Resultat<EntreeCahier>.Echec("Aucun enseignant n'est associé à ce compte.");

        var seance = await _context.Seances.FirstOrDefaultAsync(s => s.Id == seanceId);
        if (seance is null)
            return Resultat<EntreeCahier>.Echec("La séance est introuvable.");

        // Seul l'enseignant titulaire de la séance peut remplir son cahier
        if (seance.EnseignantId != enseignant.Id)
            return Resultat<EntreeCahier>.Echec("Vous n'êtes pas l'enseignant de cette séance.");

        // L'enseignant doit être affecté au programme à la date de la séance
        if (!await EstAffecteAsync(enseignant.Id, seance.ProgrammeId, seance.Date))
            return Resultat<EntreeCahier>.Echec("Vous n'êtes pas affecté à ce programme pour cette date.");

        // La séance doit être publiée pour être à disposition de l'enseignant
        if (!seance.EstPubliee)
            return Resultat<EntreeCahier>.Echec("Cette séance n'est pas encore publiée.");

        // Le programme hebdomadaire parent doit aussi être publié
        var hebdomadaire = await _context.ProgrammesHebdomadaires.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == seance.ProgrammeHebdomadaireId);

        if (hebdomadaire is null || !hebdomadaire.EstPubliee)
            return Resultat<EntreeCahier>.Echec("Le programme hebdomadaire de cette séance n'est pas publié.");

        // On ne renseigne pas un cours qui n'a pas encore eu lieu
        if (seance.Date.Date > DateTime.Today)
            return Resultat<EntreeCahier>.Echec("Impossible de remplir le cahier d'une séance à venir.");

        // Un programme clôturé fige son cahier
        var programme = await _context.Programmes.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == seance.ProgrammeId);

        if (programme is null || !programme.EstActif)
            return Resultat<EntreeCahier>.Echec("Le programme de cette séance n'est plus actif.");

        var entree = await _context.EntreesCahier.FirstOrDefaultAsync(e => e.SeanceId == seanceId);
        if (entree != null)
        {
            // Remplacement en cours d'année : le nouveau titulaire reprend le brouillon.
            // Une entrée déjà soumise ou validée garde son auteur d'origine (traçabilité).
            if (entree.EnseignantId != enseignant.Id && EstReprisePossible(entree.Statut))
            {
                entree.EnseignantId = enseignant.Id;
                await _context.SaveChangesAsync();
            }

            return Resultat<EntreeCahier>.Ok(entree);
        }

        // Le cahier parent est créé si nécessaire
        var cahier = await _cahierTexteService.ObtenirOuCreerAsync(seance.ProgrammeId);
        if (!cahier.Succes)
            return Resultat<EntreeCahier>.Echec(cahier.MessageErreur!);

        entree = new EntreeCahier
        {
            SeanceId = seanceId,
            CahierTexteId = cahier.Valeur!.Id,
            EnseignantId = enseignant.Id,
            ContenuEnseigne = string.Empty,
            Statut = StatutCahier.EnPreparation
        };

        _context.EntreesCahier.Add(entree);

        try
        {
            await _context.SaveChangesAsync();
            return Resultat<EntreeCahier>.Ok(entree);
        }
        catch (DbUpdateException)
        {
            // L'index unique a refusé un doublon créé par un appel simultané
            _context.Entry(entree).State = EntityState.Detached;

            entree = await _context.EntreesCahier.FirstOrDefaultAsync(e => e.SeanceId == seanceId);
            return entree != null
                ? Resultat<EntreeCahier>.Ok(entree)
                : Resultat<EntreeCahier>.Echec("La création de l'entrée a échoué.");
        }
    }

    // Enregistre le contenu sans soumettre. Le statut ne change pas.
    public async Task<Resultat> EnregistrerAsync(
        int entreeId,
        string applicationUserId,
        string contenuEnseigne,
        string? activitesRealisees,
        string? activitesPrevues)
    {
        var controle = await VerifierModificationAsync(entreeId, applicationUserId);
        if (!controle.Succes)
            return controle;

        var entree = controle.Valeur!;

        entree.ContenuEnseigne = contenuEnseigne?.Trim() ?? string.Empty;
        entree.ActivitesRealisees = string.IsNullOrWhiteSpace(activitesRealisees) ? null : activitesRealisees.Trim();
        entree.ActivitesPrevues = string.IsNullOrWhiteSpace(activitesPrevues) ? null : activitesPrevues.Trim();

        await _context.SaveChangesAsync();
        return Resultat.Ok();
    }

    // Soumet l'entrée à la validation du responsable pédagogique
    public async Task<Resultat> SoumettreAsync(int entreeId, string applicationUserId)
    {
        var controle = await VerifierModificationAsync(entreeId, applicationUserId);
        if (!controle.Succes)
            return Resultat.Echec(controle.Erreurs);

        var entree = controle.Valeur!;

        // Le contenu enseigné est obligatoire pour soumettre
        if (string.IsNullOrWhiteSpace(entree.ContenuEnseigne))
            return Resultat.Echec("Le contenu enseigné est obligatoire avant la soumission.");

        entree.Statut = StatutCahier.EnAttente;
        entree.DateSoumission = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return Resultat.Ok();
    }

    // --- Contrôles internes ---

    // La reprise n'est possible que sur un travail non encore transmis
    private static bool EstReprisePossible(StatutCahier statut)
        => statut is StatutCahier.EnPreparation or StatutCahier.Retourne;

    private async Task<Resultat<EntreeCahier>> VerifierModificationAsync(int entreeId, string applicationUserId)
    {
        var entree = await _context.EntreesCahier.FirstOrDefaultAsync(e => e.Id == entreeId);
        if (entree is null)
            return Resultat<EntreeCahier>.Echec("L'entrée de cahier est introuvable.");

        var enseignant = await TrouverEnseignantAsync(applicationUserId);
        if (enseignant is null)
            return Resultat<EntreeCahier>.Echec("Aucun enseignant n'est associé à ce compte.");

        if (entree.EnseignantId != enseignant.Id)
            return Resultat<EntreeCahier>.Echec("Vous n'êtes pas l'auteur de cette entrée.");

        if (entree.Statut == StatutCahier.Valide)
            return Resultat<EntreeCahier>.Echec("Une entrée validée ne peut plus être modifiée.");

        if (entree.Statut == StatutCahier.EnAttente)
            return Resultat<EntreeCahier>.Echec("Une entrée en attente de validation ne peut pas être modifiée.");

        return Resultat<EntreeCahier>.Ok(entree);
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