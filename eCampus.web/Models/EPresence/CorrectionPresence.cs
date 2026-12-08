using eCampus.web.Models.Enums;

namespace eCampus.web.Models;

public class CorrectionPresence
{
    public int Id { get; set; }
    public int FeuillePresenceId { get; set; }
    public FeuillePresence FeuillePresence { get; set; } = null!;

    public StatutPresence AncienStatut { get; set; }
    public double AnciennesHeuresAbsence { get; set; }
    public double AnciennesHeuresPresence { get; set; }

    public StatutPresence NouveauStatut { get; set; }
    public double NouvellesHeuresAbsence { get; set; }
    public double NouvellesHeuresPresence { get; set; }

    public string AuteurUserId { get; set; } = string.Empty;
    public ApplicationUser Auteur { get; set; } = null!;
    public DateTime DateCorrectionUtc { get; set; } = DateTime.UtcNow;
    public string? Motif { get; set; }
}
