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

public class EntreeCahierTexte
{
    public int Id { get; set; }
    public int CahierTexteId { get; set; }
    public CahierTexte CahierTexte { get; set; } = null!;

    public int SeanceId { get; set; }
    public Seance Seance { get; set; } = null!;

    // Auteur courant (enseignant qui a rempli/repris)
    public int AuteurEnseignantId { get; set; }
    public Enseignant AuteurEnseignant { get; set; } = null!;

    public string? ContenuEnseigne { get; set; }
    public string? ActivitesRealisees { get; set; }
    public string? ActivitesPrevues { get; set; }

    public StatutEntreeCahier Statut { get; set; } = StatutEntreeCahier.EnPreparation;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAtUtc { get; set; }
    public DateTime? SoumisLeUtc { get; set; }
    public string? SoumisParUserId { get; set; }

    public ICollection<DecisionCahierTexte> Decisions { get; set; } = new List<DecisionCahierTexte>();
}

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
