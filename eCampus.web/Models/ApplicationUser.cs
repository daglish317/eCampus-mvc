using Microsoft.AspNetCore.Identity;

namespace eCampus.web.Models;

public class ApplicationUser : IdentityUser
{
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public bool MustChangePassword { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;

    public Enseignant? Enseignant { get; set; }
    public Etudiant? Etudiant { get; set; }
}
