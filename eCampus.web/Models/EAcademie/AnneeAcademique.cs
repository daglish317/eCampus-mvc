namespace eCampus.web.Models;

public class AnneeAcademique
{
    public int Id { get; set; }
    public string Libelle { get; set; } = string.Empty; // ex: 2025-2026
    public DateOnly DateDebut { get; set; }
    public DateOnly DateFin { get; set; }
    public bool EstActive { get; set; }

    public ICollection<Semestre> Semestres { get; set; } = new List<Semestre>();
    public ICollection<Inscription> Inscriptions { get; set; } = new List<Inscription>();
}
