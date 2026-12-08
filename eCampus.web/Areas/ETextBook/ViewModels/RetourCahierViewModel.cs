using System.ComponentModel.DataAnnotations;

namespace eCampus.web.Areas.ETextBook.ViewModels;

public class RetourCahierViewModel
{
    public int EntreeCahierId { get; set; }

    [Required(ErrorMessage = "Le commentaire est obligatoire pour un retour.")]
    [StringLength(2000, MinimumLength = 3, ErrorMessage = "Le commentaire doit faire entre 3 et 2000 caractères.")]
    public string Commentaire { get; set; } = string.Empty;
}