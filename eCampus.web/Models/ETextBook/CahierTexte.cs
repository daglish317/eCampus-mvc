using eCampus.web.Models.Enums;

namespace eCampus.web.Models;

public class CahierTexte
{
    public int Id { get; set; }
    public int ProgrammeId { get; set; }
    public Programme Programme { get; set; } = null!;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public ICollection<EntreeCahierTexte> Entrees { get; set; } = new List<EntreeCahierTexte>();
}
