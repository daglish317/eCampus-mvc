namespace eCampus.web.Models;

public class Programme
{
    public int Id { get; set; }
    public int MatiereId { get; set; }
    public Matiere Matiere { get; set; } = null!;
    public int NiveauId { get; set; }
    public Niveau Niveau { get; set; } = null!;
    public int SemestreId { get; set; }
    public Semestre Semestre { get; set; } = null!;
    public int AnneeAcademiqueId { get; set; }
    public AnneeAcademique AnneeAcademique { get; set; } = null!;

    public string? Code { get; set; }
    public bool EstActif { get; set; } = true;

    public ICollection<AffectationEnseignant> Affectations { get; set; } = new List<AffectationEnseignant>();
    public ICollection<ProgrammeHebdomadaire> ProgrammesHebdomadaires { get; set; } = new List<ProgrammeHebdomadaire>();
    public CahierTexte? CahierTexte { get; set; }
}
