using eCampus.web.Services.Admin;
using eCampus.web.Services.ETextBook;

namespace eCampus.web.ViewModels;

public class DashboardAdminViewModel
{
    public int TotalComptes { get; set; }
    public int ComptesActifs { get; set; }
    public int ComptesDesactives { get; set; }
    public int Enseignants { get; set; }
    public int Responsables { get; set; }
    public int Administrateurs { get; set; }
    public int Etudiants { get; set; }
}

public class DashboardResponsableViewModel
{
    public int EntreesEnAttente { get; set; }
    public int NombreProgrammes { get; set; }
    public IReadOnlyList<LigneEntreeEnAttente> FileAttente { get; set; } = [];
}

public class DashboardEnseignantViewModel
{
    public int TotalSeances { get; set; }
    public int NonRemplies { get; set; }
    public int EnPreparation { get; set; }
    public int Retournees { get; set; }
    public int EnAttente { get; set; }
    public int Validees { get; set; }
    public IReadOnlyList<LigneSeanceCahier> ARemplir { get; set; } = [];
}

public class DashboardEtudiantViewModel
{
    public int NombreCahiers { get; set; }
    public IReadOnlyList<LigneCahierEtudiant> DerniersCahiers { get; set; } = [];
}