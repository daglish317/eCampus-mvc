using eCampus.web.Models.Enums;

namespace eCampus.web.Models;

public class FeuillePresence
{
    public int Id { get; set; }
    public int SeanceId { get; set; }
    public Seance Seance { get; set; } = null!;
    public int EtudiantId { get; set; }
    public Etudiant Etudiant { get; set; } = null!;

    public StatutPresence Statut { get; set; }
    // Heures d'absence saisies (pour AbsencePartielle) ou calculées
    public double HeuresAbsence { get; set; }
    public double HeuresPresence { get; set; }

    public string EnregistreParUserId { get; set; } = string.Empty;
    public ApplicationUser EnregistrePar { get; set; } = null!;
    public DateTime EnregistreLeUtc { get; set; } = DateTime.UtcNow;

    public DateTime? ModifieLeUtc { get; set; }
    public string? ModifieParUserId { get; set; }
    public ApplicationUser? ModifiePar { get; set; }

    public ICollection<CorrectionPresence> Corrections { get; set; } = new List<CorrectionPresence>();
}
