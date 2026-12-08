using eCampus.web.Common;
using eCampus.web.Data;
using eCampus.web.Models.EAcademie;
using eCampus.web.Models.EBabillard;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace eCampus.web.Services.EBabillard;

// Données d'une nouvelle publication. Le fichier est déjà enregistré sur disque par l'appelant :
// le service ne reçoit que ses métadonnées.
public record DemandePublication(
    string Titre,
    string? Description,
    string NomFichier,
    string CheminFichier,
    long TailleOctets,
    int? ClasseId = null,
    int? MatiereId = null,
    int? ProgrammeId = null,
    string? ProfilCible = null,
    DateTime? DateExpiration = null);

// Critères de consultation : chaque critère renseigné restreint la liste
public record FiltrePublication(
    int? ClasseId = null,
    int? MatiereId = null,
    int? ProgrammeId = null);

public class PublicationService
{
    public const long TailleMaxOctets = 10 * 1024 * 1024; // 10 Mo

    private static readonly string[] ExtensionsAutorisees =
        [".pdf", ".doc", ".docx", ".xls", ".xlsx", ".ppt", ".pptx", ".txt", ".png", ".jpg", ".jpeg"];

    private static readonly string[] ProfilsCiblables =
        [Roles.Enseignant, Roles.Etudiant, Roles.ResponsablePedagogique];

    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public PublicationService(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // Publie un document sur le babillard
    public async Task<Resultat<Publication>> PublierAsync(string applicationUserId, DemandePublication demande)
    {
        var utilisateur = await _userManager.FindByIdAsync(applicationUserId);
        if (utilisateur is null)
            return Resultat<Publication>.Echec("Utilisateur introuvable.");

        var roles = await _userManager.GetRolesAsync(utilisateur);
        var estGestionnaire = EstGestionnaire(roles);
        var estEnseignant = roles.Contains(Roles.Enseignant);

        // RG12.6 : seuls les enseignants et les gestionnaires publient
        if (!estGestionnaire && !estEnseignant)
            return Resultat<Publication>.Echec("Vous n'avez pas le droit de publier sur le babillard.");

        // RG12.1 : titre obligatoire, 200 caractères maximum
        var titre = demande.Titre?.Trim() ?? string.Empty;
        if (titre.Length == 0)
            return Resultat<Publication>.Echec("Le titre est obligatoire.");
        if (titre.Length > 200)
            return Resultat<Publication>.Echec("Le titre ne doit pas dépasser 200 caractères.");

        if (demande.Description is { Length: > 2000 })
            return Resultat<Publication>.Echec("La description ne doit pas dépasser 2000 caractères.");

        // RG12.2 : document obligatoire, d'un type autorisé
        if (string.IsNullOrWhiteSpace(demande.NomFichier) || string.IsNullOrWhiteSpace(demande.CheminFichier))
            return Resultat<Publication>.Echec("Un document est obligatoire.");

        var extension = Path.GetExtension(demande.NomFichier).ToLowerInvariant();
        if (!ExtensionsAutorisees.Contains(extension))
            return Resultat<Publication>.Echec(
                $"Type de fichier non autorisé. Types acceptés : {string.Join(", ", ExtensionsAutorisees)}.");

        // RG12.3 : taille limitée
        if (demande.TailleOctets <= 0)
            return Resultat<Publication>.Echec("Le document est vide.");
        if (demande.TailleOctets > TailleMaxOctets)
            return Resultat<Publication>.Echec("Le document dépasse la taille maximale de 10 Mo.");

        // RG12.5 : l'expiration doit être dans le futur
        if (demande.DateExpiration.HasValue && demande.DateExpiration.Value <= DateTime.UtcNow)
            return Resultat<Publication>.Echec("La date d'expiration doit être dans le futur.");

        // RG12.4 : le profil ciblé doit être valide et les cibles doivent exister
        if (demande.ProfilCible is not null && !ProfilsCiblables.Contains(demande.ProfilCible))
            return Resultat<Publication>.Echec("Le profil ciblé est invalide.");

        if (demande.ClasseId.HasValue && !await _context.Classes.AnyAsync(c => c.Id == demande.ClasseId))
            return Resultat<Publication>.Echec("La classe ciblée est introuvable.");

        if (demande.MatiereId.HasValue && !await _context.Matieres.AnyAsync(m => m.Id == demande.MatiereId))
            return Resultat<Publication>.Echec("La matière ciblée est introuvable.");

        if (demande.ProgrammeId.HasValue && !await _context.Programmes.AnyAsync(p => p.Id == demande.ProgrammeId))
            return Resultat<Publication>.Echec("L'enseignement ciblé est introuvable.");

        // RG12.7 : un enseignant (non gestionnaire) publie uniquement pour un enseignement auquel il est affecté
        if (!estGestionnaire)
        {
            if (!demande.ProgrammeId.HasValue)
                return Resultat<Publication>.Echec("Vous devez choisir l'enseignement concerné par cette publication.");

            var aujourdhui = DateTime.UtcNow;
            var affecte = await _context.Affectations.AnyAsync(a =>
                a.Enseignant!.ApplicationUserId == applicationUserId &&
                a.ProgrammeId == demande.ProgrammeId &&
                a.DateDebut <= aujourdhui &&
                (a.DateFin == null || a.DateFin >= aujourdhui));
            if (!affecte)
                return Resultat<Publication>.Echec("Vous n'êtes pas affecté à cet enseignement.");
        }

        var publication = new Publication
        {
            Titre = titre,
            Description = string.IsNullOrWhiteSpace(demande.Description) ? null : demande.Description.Trim(),
            NomFichier = demande.NomFichier.Trim(),
            CheminFichier = demande.CheminFichier.Trim(),
            TailleOctets = demande.TailleOctets,
            AuteurId = applicationUserId,
            ClasseId = demande.ClasseId,
            MatiereId = demande.MatiereId,
            ProgrammeId = demande.ProgrammeId,
            ProfilCible = demande.ProfilCible,
            DateExpiration = demande.DateExpiration
        };

        _context.Publications.Add(publication);
        await _context.SaveChangesAsync();

        return Resultat<Publication>.Ok(publication);
    }

    // Liste les publications visibles par l'utilisateur, filtrées par classe, matière ou enseignement
    public async Task<Resultat<IReadOnlyList<Publication>>> ConsulterAsync(
        string applicationUserId, FiltrePublication? filtre = null)
    {
        var utilisateur = await _userManager.FindByIdAsync(applicationUserId);
        if (utilisateur is null)
            return Resultat<IReadOnlyList<Publication>>.Echec("Utilisateur introuvable.");

        var roles = await _userManager.GetRolesAsync(utilisateur);
        var maintenant = DateTime.UtcNow;

        var requete = _context.Publications
            .Include(p => p.Auteur)
            .Include(p => p.Classe)
            .Include(p => p.Matiere)
            .Include(p => p.Programme!).ThenInclude(pr => pr.Matiere)
            .Where(p => !p.EstArchivee)
            .Where(p => p.DateExpiration == null || p.DateExpiration > maintenant);

        // RG12.8 : la publication ciblant un profil n'est visible que par ce profil (les gestionnaires voient tout)
        if (!EstGestionnaire(roles))
        {
            var profils = roles.ToList();
            requete = requete.Where(p => p.ProfilCible == null || profils.Contains(p.ProfilCible));
        }

        if (filtre?.ClasseId is int classeId)
            requete = requete.Where(p => p.ClasseId == classeId);
        if (filtre?.MatiereId is int matiereId)
            requete = requete.Where(p => p.MatiereId == matiereId);
        if (filtre?.ProgrammeId is int programmeId)
            requete = requete.Where(p => p.ProgrammeId == programmeId);

        var liste = await requete
            .OrderByDescending(p => p.DatePublication)
            .ToListAsync();

        return Resultat<IReadOnlyList<Publication>>.Ok(liste);
    }

    // Retourne une publication visible par l'utilisateur (utilisé pour le téléchargement)
    public async Task<Resultat<Publication>> ObtenirAsync(int publicationId, string applicationUserId)
    {
        var utilisateur = await _userManager.FindByIdAsync(applicationUserId);
        if (utilisateur is null)
            return Resultat<Publication>.Echec("Utilisateur introuvable.");

        var publication = await _context.Publications.FirstOrDefaultAsync(p => p.Id == publicationId);
        if (publication is null || publication.EstArchivee ||
            (publication.DateExpiration.HasValue && publication.DateExpiration <= DateTime.UtcNow))
            return Resultat<Publication>.Echec("La publication est introuvable.");

        var roles = await _userManager.GetRolesAsync(utilisateur);
        if (!EstGestionnaire(roles) && publication.ProfilCible is not null && !roles.Contains(publication.ProfilCible))
            return Resultat<Publication>.Echec("Vous n'avez pas accès à cette publication.");

        return Resultat<Publication>.Ok(publication);
    }

    // Retire une publication du babillard (retrait logique). Réservé à son auteur et aux gestionnaires.
    public async Task<Resultat> ArchiverAsync(int publicationId, string applicationUserId)
    {
        var utilisateur = await _userManager.FindByIdAsync(applicationUserId);
        if (utilisateur is null)
            return Resultat.Echec("Utilisateur introuvable.");

        var publication = await _context.Publications.FirstOrDefaultAsync(p => p.Id == publicationId);
        if (publication is null)
            return Resultat.Echec("La publication est introuvable.");

        var roles = await _userManager.GetRolesAsync(utilisateur);
        if (publication.AuteurId != applicationUserId && !EstGestionnaire(roles))
            return Resultat.Echec("Vous ne pouvez retirer que vos propres publications.");

        if (publication.EstArchivee)
            return Resultat.Echec("La publication est déjà retirée.");

        publication.EstArchivee = true;
        await _context.SaveChangesAsync();
        return Resultat.Ok();
    }

    // Gestionnaires du babillard : ils publient partout et voient tout
    private static bool EstGestionnaire(IEnumerable<string> roles)
        => roles.Contains(Roles.AdministrateurSysteme) || roles.Contains(Roles.ResponsablePedagogique);
}
