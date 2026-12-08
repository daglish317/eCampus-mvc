namespace eCampus.web.Models;

public class Seance
{
    public int Id { get; set; }
    public int ProgrammeHebdomadaireId { get; set; }
    public ProgrammeHebdomadaire ProgrammeHebdomadaire { get; set; } = null!;

    public DateOnly DateSeance { get; set; }
    public TimeOnly HeureDebut { get; set; }
    public TimeOnly HeureFin { get; set; }
    public string Salle { get; set; } = string.Empty;

    // Enseignant titulaire attribué à la séance
    public int EnseignantId { get; set; }
    public Enseignant Enseignant { get; set; } = null!;

    public bool EstPublie { get; set; }
    public DateTime? PublieLeUtc { get; set; }
    public string? PublieParUserId { get; set; }
    public ApplicationUser? PubliePar { get; set; }

    public EntreeCahierTexte? EntreeCahier { get; set; }
    public ICollection<FeuillePresence> FeuillesPresence { get; set; } = new List<FeuillePresence>();

    public TimeSpan Duree => HeureFin - HeureDebut;
}
