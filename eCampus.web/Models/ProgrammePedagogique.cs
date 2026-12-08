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

public class AffectationEnseignant
{
    public int Id { get; set; }
    public int EnseignantId { get; set; }
    public Enseignant Enseignant { get; set; } = null!;
    public int ProgrammeId { get; set; }
    public Programme Programme { get; set; } = null!;
    public DateOnly DateDebut { get; set; }
    public DateOnly? DateFin { get; set; }

    public bool EstActiveA(DateOnly date) => DateDebut <= date && (DateFin == null || DateFin >= date);
}
