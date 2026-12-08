namespace eCampus.web.Models.Enums;

public enum StatutEntreeCahier
{
    NonRempli = 0,
    EnPreparation = 1,
    EnAttente = 2,
    Valide = 3,
    Retourne = 4
}

public enum TypeDecisionCahier
{
    Valide = 1,
    Retourne = 2
}

public enum StatutPresence
{
    Present = 1,
    Absent = 2,
    AbsencePartielle = 3
}
