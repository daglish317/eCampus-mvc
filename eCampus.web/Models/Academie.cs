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

public class Semestre
{
    public int Id { get; set; }
    public string Libelle { get; set; } = string.Empty;
    public int AnneeAcademiqueId { get; set; }
    public AnneeAcademique AnneeAcademique { get; set; } = null!;
}

public class Niveau
{
    public int Id { get; set; }
    public string Libelle { get; set; } = string.Empty;
    public ICollection<Classe> Classes { get; set; } = new List<Classe>();
}

public class Classe
{
    public int Id { get; set; }
    public string Libelle { get; set; } = string.Empty;
    public int NiveauId { get; set; }
    public Niveau Niveau { get; set; } = null!;
    public ICollection<Inscription> Inscriptions { get; set; } = new List<Inscription>();
}

public class Matiere
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Libelle { get; set; } = string.Empty;
}
