namespace eCampus.web.Models;

public class Semestre
{
    public int Id { get; set; }
    public string Libelle { get; set; } = string.Empty;
    public int AnneeAcademiqueId { get; set; }
    public AnneeAcademique AnneeAcademique { get; set; } = null!;
}
