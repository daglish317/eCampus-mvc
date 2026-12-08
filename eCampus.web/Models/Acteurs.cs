namespace eCampus.web.Models;

public class Enseignant
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;
    public ICollection<AffectationEnseignant> Affectations { get; set; } = new List<AffectationEnseignant>();
}

public class Etudiant
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;
    public string Matricule { get; set; } = string.Empty;
    public ICollection<Inscription> Inscriptions { get; set; } = new List<Inscription>();
}
