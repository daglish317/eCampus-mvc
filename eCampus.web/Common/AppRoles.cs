namespace eCampus.web.Common;

public static class AppRoles
{
    public const string AdminSysteme = "AdministrateurSysteme";
    public const string ResponsablePedagogique = "ResponsablePedagogique";
    public const string Enseignant = "Enseignant";
    public const string Etudiant = "Etudiant";

    public static readonly string[] All = [AdminSysteme, ResponsablePedagogique, Enseignant, Etudiant];
}
