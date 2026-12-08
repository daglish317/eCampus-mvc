namespace eCampus.web.Models;

public class Inscription
{
    public int Id { get; set; }
    public int EtudiantId { get; set; }
    public Etudiant Etudiant { get; set; } = null!;
    public int ClasseId { get; set; }
    public Classe Classe { get; set; } = null!;
    public int AnneeAcademiqueId { get; set; }
    public AnneeAcademique AnneeAcademique { get; set; } = null!;
    public DateTime DateInscription { get; set; } = DateTime.UtcNow;
}
