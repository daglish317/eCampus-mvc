namespace eCampus.web.Models;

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
