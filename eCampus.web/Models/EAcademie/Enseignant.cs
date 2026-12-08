namespace eCampus.web.Models;

public class Enseignant
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;

    public ICollection<AffectationEnseignant> Affectations { get; set; } = new List<AffectationEnseignant>();
}
