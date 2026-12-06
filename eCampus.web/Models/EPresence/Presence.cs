using System.ComponentModel.DataAnnotations;
using eCampus.web.Models.EAcademie;

namespace eCampus.web.Models.EPresence;

// Présence ou absence d'un étudiant pour un appel donné
public class Presence
{
    public int Id { get; set; }

    public int AppelSeanceId { get; set; }
    public AppelSeance? AppelSeance { get; set; }

    public int EtudiantId { get; set; }
    public Etudiant? Etudiant { get; set; }

    public StatutPresence Statut { get; set; }

    // Motif facultatif, conservé uniquement pour une absence (RG11.6)
    [MaxLength(500)]
    public string? Motif { get; set; }

    public DateTime DateEnregistrement { get; set; } = DateTime.UtcNow;
}
