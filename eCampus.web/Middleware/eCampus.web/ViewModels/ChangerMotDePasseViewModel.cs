using System.ComponentModel.DataAnnotations;

namespace eCampus.web.ViewModels;

public class ChangerMotDePasseViewModel
{
    [Required(ErrorMessage = "Le mot de passe actuel est obligatoire.")]
    [DataType(DataType.Password)]
    [Display(Name = "Mot de passe reçu")]
    public string MotDePasseActuel { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le nouveau mot de passe est obligatoire.")]
    [DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Au moins 8 caractères.")]
    [Display(Name = "Nouveau mot de passe")]
    public string Nouveau { get; set; } = string.Empty;

    [Required(ErrorMessage = "La confirmation est obligatoire.")]
    [DataType(DataType.Password)]
    [Compare(nameof(Nouveau), ErrorMessage = "La confirmation ne correspond pas.")]
    [Display(Name = "Confirmer le nouveau mot de passe")]
    public string Confirmation { get; set; } = string.Empty;

    // true à la première connexion : le changement est imposé, pas choisi
    public bool EstObligatoire { get; set; }
}