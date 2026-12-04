namespace eCampus.web.Services.Admin;

// Ligne de la liste des comptes utilisateurs
public record LigneCompte
{
    public string Id { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Nom { get; init; } = string.Empty;
    public string Prenom { get; init; } = string.Empty;
    public IReadOnlyList<string> Roles { get; init; } = [];
    public bool EstVerrouille { get; init; }

    public string NomComplet => $"{Prenom} {Nom}".Trim();
}