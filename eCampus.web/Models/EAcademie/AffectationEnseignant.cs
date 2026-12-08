namespace eCampus.web.Models;

public class AffectationEnseignant
{
    public int Id { get; set; }
    public int EnseignantId { get; set; }
    public Enseignant Enseignant { get; set; } = null!;
    public int ProgrammeId { get; set; }
    public Programme Programme { get; set; } = null!;
    public DateOnly DateDebut { get; set; }
    public DateOnly? DateFin { get; set; }

    public bool EstActiveA(DateOnly date) => DateDebut <= date && (DateFin == null || DateFin >= date);
}
