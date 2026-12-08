using eCampus.web.Models.EAcademie;

namespace eCampus.web.Models.EPresence;

// Cahier d'appel d'une séance (RG11.1 : un seul appel par séance)
public class AppelSeance
{
    public int Id { get; set; }

    public int SeanceId { get; set; }
    public Seance? Seance { get; set; }

    // Enseignant qui fait l'appel (RG11.2)
    public int EnseignantId { get; set; }
    public Enseignant? Enseignant { get; set; }

    public DateTime DateOuverture { get; set; } = DateTime.UtcNow;

    // Un appel clôturé est figé (RG11.8)
    public bool EstCloture { get; set; } = false;
    public DateTime? DateCloture { get; set; }

    public ICollection<Presence> Presences { get; set; } = new List<Presence>();
}
