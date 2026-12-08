namespace eCampus.web.Common;

public static class ReglesCompte
{
    // Tous les comptes de la plateforme doivent appartenir à l'établissement
    public const string DomaineEmail = "@saintjeaningenieur.org";

    public static bool EmailAutorise(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        var valeur = email.Trim();

        if (!valeur.EndsWith(DomaineEmail, StringComparison.OrdinalIgnoreCase))
            return false;

        // Il faut une partie locale avant le domaine : "@saintjeaningenieur.org" seul est invalide
        return valeur.Length > DomaineEmail.Length;
    }
}