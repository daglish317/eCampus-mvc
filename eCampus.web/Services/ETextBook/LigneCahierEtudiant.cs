namespace eCampus.web.Services.ETextBook;

// Cahier validé, tel qu'un étudiant le consulte. Lecture seule.
public record LigneCahierEtudiant
{
    public int EntreeCahierId { get; init; }
    public string Matiere { get; init; } = string.Empty;
    public DateTime DateSeance { get; init; }
    public TimeSpan HeureDebut { get; init; }
    public TimeSpan Duree { get; init; }
    public string Salle { get; init; } = string.Empty;
    public string ContenuEnseigne { get; init; } = string.Empty;
    public string? ActivitesRealisees { get; init; }
    public string? ActivitesPrevues { get; init; }
    public string EnseignantNom { get; init; } = string.Empty;
    public string EnseignantPrenom { get; init; } = string.Empty;

    public string EnseignantComplet => $"{EnseignantPrenom} {EnseignantNom}".Trim();
}