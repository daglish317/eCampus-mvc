using System.ComponentModel.DataAnnotations;
using eCampus.web.Common;

namespace eCampus.web.ViewModels;

public class CreateCompteViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [StringLength(100)]
    [Display(Name = "Nom")]
    public string Nom { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le prénom est obligatoire.")]
    [StringLength(100)]
    [Display(Name = "Prénom")]
    public string Prenom { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'email est obligatoire.")]
    [EmailAddress(ErrorMessage = "Format d'email invalide.")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le mot de passe temporaire est obligatoire.")]
    [DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Au moins 8 caractères.")]
    [Display(Name = "Mot de passe temporaire")]
    public string MotDePasse { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    [Compare(nameof(MotDePasse), ErrorMessage = "La confirmation ne correspond pas.")]
    [Display(Name = "Confirmer le mot de passe")]
    public string Confirmation { get; set; } = string.Empty;

    // Requis uniquement pour un étudiant (RG06.1 : matricule unique)
    [StringLength(30)]
    [Display(Name = "Matricule")]
    public string? Matricule { get; set; }

    // Rôle cible, pour le titre et les champs affichés
    public string Role { get; set; } = string.Empty;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!ReglesCompte.EmailAutorise(Email))
            yield return new ValidationResult(
                $"L'email doit se terminer par {ReglesCompte.DomaineEmail}.",
                [nameof(Email)]);

        if (Role == Roles.Etudiant && string.IsNullOrWhiteSpace(Matricule))
            yield return new ValidationResult(
                "Le matricule est obligatoire pour un étudiant.",
                [nameof(Matricule)]);
    }
}