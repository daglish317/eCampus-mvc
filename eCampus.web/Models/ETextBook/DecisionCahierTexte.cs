using eCampus.web.Models.Enums;

namespace eCampus.web.Models;

public class DecisionCahierTexte
{
    public int Id { get; set; }
    public int EntreeCahierTexteId { get; set; }
    public EntreeCahierTexte EntreeCahierTexte { get; set; } = null!;

    public TypeDecisionCahier TypeDecision { get; set; }
    public string? Commentaire { get; set; }

    public string AuteurUserId { get; set; } = string.Empty;
    public ApplicationUser Auteur { get; set; } = null!;
    public DateTime DateDecisionUtc { get; set; } = DateTime.UtcNow;
}
