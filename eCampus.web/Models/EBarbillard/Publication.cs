using System.ComponentModel.DataAnnotations;
using eCampus.web.Models.EAcademie;

namespace eCampus.web.Models.EBabillard;

// Document publié sur le babillard. Les champs de ciblage sont facultatifs et se cumulent :
// aucun ciblage = visible par tous les utilisateurs connectés.
public class Publication
{
    public int Id { get; set; }

    [Required, StringLength(200)]
    public string Titre { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; set; }

    // Document publié (le fichier lui-même est stocké sur disque, ici seulement ses métadonnées)
    [Required, StringLength(255)]
    public string NomFichier { get; set; } = string.Empty;

    [Required, StringLength(500)]
    public string CheminFichier { get; set; } = string.Empty;

    public long TailleOctets { get; set; }

    // Auteur de la publication (RG12.6)
    public string AuteurId { get; set; } = string.Empty;
    public ApplicationUser? Auteur { get; set; }

    // Ciblage : par classe, par matière, par enseignement (programme) et par profil
    public int? ClasseId { get; set; }
    public Classe? Classe { get; set; }

    public int? MatiereId { get; set; }
    public Matiere? Matiere { get; set; }

    public int? ProgrammeId { get; set; }
    public Programme? Programme { get; set; }

    // Un des noms de Roles (Enseignant, Etudiant, ResponsablePedagogique) ; null = tous les profils
    [StringLength(50)]
    public string? ProfilCible { get; set; }

    public DateTime DatePublication { get; set; } = DateTime.UtcNow;

    // Après cette date la publication n'est plus affichée (RG12.5)
    public DateTime? DateExpiration { get; set; }

    // Retrait logique : on ne supprime pas, on archive
    public bool EstArchivee { get; set; } = false;
}
