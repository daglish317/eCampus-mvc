using System.ComponentModel.DataAnnotations;
using eCampus.web.Models.ETextBook;

namespace eCampus.web.Areas.ETextBook.ViewModels;

public class RemplirCahierViewModel
{
    public int EntreeCahierId { get; set; }
    public int SeanceId { get; set; }
    public DateTime DateSeance { get; set; }
    public StatutCahier Statut { get; set; }

    // Motif du dernier retour, pour que l'enseignant sache quoi corriger
    public string? CommentaireRetour { get; set; }

    [StringLength(2000, ErrorMessage = "Le contenu ne peut dépasser 2000 caractères.")]
    [Display(Name = "Contenu enseigné")]
    public string ContenuEnseigne { get; set; } = string.Empty;

    [StringLength(2000)]
    [Display(Name = "Activités réalisées")]
    public string? ActivitesRealisees { get; set; }

    [StringLength(2000)]
    [Display(Name = "Activités prévues")]
    public string? ActivitesPrevues { get; set; }

    // Une entrée validée ou en attente n'est plus modifiable
    public bool EstModifiable => Statut is StatutCahier.EnPreparation or StatutCahier.Retourne;
}