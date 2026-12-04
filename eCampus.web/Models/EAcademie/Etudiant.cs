using System.ComponentModel.DataAnnotations;

namespace eCampus.web.Models.EAcademie
{
public class Etudiant
{
    public int Id { get; set; }

    [Required, StringLength(30)]
    public string Matricule { get; set; } = ""; 

    [Required, StringLength(100)]
    public string Nom { get; set; } = "";
    [Required, StringLength(100)]
    public string Prenom { get; set; } = "";

    public string? ApplicationUserId { get; set; }
    public ApplicationUser? ApplicationUser { get; set; }

    // Navigation
    public ICollection<Inscription> Inscriptions { get; set; } = new List<Inscription>();
}
}