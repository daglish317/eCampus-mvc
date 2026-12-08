namespace eCampus.web.Models;

public class Annonce
{
    public int Id { get; set; }
    public string Titre { get; set; } = string.Empty;
    public string Contenu { get; set; } = string.Empty;

    public string AuteurUserId { get; set; } = string.Empty;
    public ApplicationUser Auteur { get; set; } = null!;
    public DateTime PublieeLeUtc { get; set; } = DateTime.UtcNow;
}
