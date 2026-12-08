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

public class AlerteAbsence
{
    public int Id { get; set; }
    public int EtudiantId { get; set; }
    public Etudiant Etudiant { get; set; } = null!;
    public int AnneeAcademiqueId { get; set; }
    public AnneeAcademique AnneeAcademique { get; set; } = null!;

    public double CumulHeuresAbsence { get; set; }
    public int SeuilHeures { get; set; }
    public DateTime DeclencheeLeUtc { get; set; } = DateTime.UtcNow;
    public bool EstConsultee { get; set; }
    public DateTime? ConsulteLeUtc { get; set; }
    public string? ConsulteParUserId { get; set; }
}
