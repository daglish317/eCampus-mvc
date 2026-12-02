using eCampus.web.Models.ETextBook;

namespace eCampus.web.Services.ETextBook;

// Ligne de la liste des séances d'un programme, avec l'état du cahier
public record LigneSeanceCahier
{
    public int SeanceId { get; init; }
    public DateTime Date { get; init; }
    public TimeSpan HeureDebut { get; init; }
    public TimeSpan Duree { get; init; }
    public string Salle { get; init; } = string.Empty;

    // Null si aucune entrée n'a encore été créée pour cette séance
    public int? EntreeCahierId { get; init; }

    // NonRempli quand EntreeCahierId est null
    public StatutCahier Statut { get; init; }
}

// Ligne de la file d'attente du responsable pédagogique
public record LigneEntreeEnAttente
{
    public int EntreeCahierId { get; init; }
    public int SeanceId { get; init; }
    public DateTime DateSeance { get; init; }
    public string Matiere { get; init; } = string.Empty;
    public string Niveau { get; init; } = string.Empty;
    public string EnseignantNom { get; init; } = string.Empty;
    public string EnseignantPrenom { get; init; } = string.Empty;
    public DateTime? DateSoumission { get; init; }

    public string EnseignantComplet => $"{EnseignantPrenom} {EnseignantNom}".Trim();
}

// Une décision de l'historique
public record LigneDecision
{
    public TypeDecisionCahier Decision { get; init; }
    public string? Commentaire { get; init; }
    public DateTime DateDecision { get; init; }
    public string AuteurNom { get; init; } = string.Empty;
    public string AuteurPrenom { get; init; } = string.Empty;

    public string AuteurComplet => $"{AuteurPrenom} {AuteurNom}".Trim();
}

// Détail complet d'une entrée
public record DetailEntreeCahier
{
    public int EntreeCahierId { get; init; }
    public int SeanceId { get; init; }
    public DateTime DateSeance { get; init; }
    public string ContenuEnseigne { get; init; } = string.Empty;
    public string? ActivitesRealisees { get; init; }
    public string? ActivitesPrevues { get; init; }
    public StatutCahier Statut { get; init; }
    public DateTime? DateSoumission { get; init; }
    public IReadOnlyList<LigneDecision> Decisions { get; init; } = [];
}

// Suivi des heures d'un programme (EF08)
public record SuiviHeures
{
    public int NombreSeances { get; init; }
    public int NombreValidees { get; init; }
    public int NombreEnAttente { get; init; }
    public int NombreNonRemplies { get; init; }
    public TimeSpan HeuresPrevues { get; init; }
    public TimeSpan HeuresRealisees { get; init; }
}