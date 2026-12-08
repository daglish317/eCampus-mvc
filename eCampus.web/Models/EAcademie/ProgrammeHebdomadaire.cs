namespace eCampus.web.Models;

public class ProgrammeHebdomadaire
{
    public int Id { get; set; }
    public int ProgrammeId { get; set; }
    public Programme Programme { get; set; } = null!;

    public DateOnly SemaineDebut { get; set; }
    public DateOnly SemaineFin { get; set; }
    public bool EstPublie { get; set; }
    public DateTime? PublieLeUtc { get; set; }
    public string? PublieParUserId { get; set; }
    public ApplicationUser? PubliePar { get; set; }

    public ICollection<Seance> Seances { get; set; } = new List<Seance>();
}
