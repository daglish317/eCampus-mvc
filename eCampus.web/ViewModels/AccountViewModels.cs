using System.ComponentModel.DataAnnotations;

namespace eCampus.web.ViewModels;

public class CreateUserVm
{
    [Required, Display(Name = "Nom")]
    public string Nom { get; set; } = string.Empty;

    [Required, Display(Name = "Prénom")]
    public string Prenom { get; set; } = string.Empty;

    [Required, EmailAddress, Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required, DataType(DataType.Password), Display(Name = "Mot de passe initial")]
    public string TempPassword { get; set; } = string.Empty;

    // Pour étudiant uniquement
    [Display(Name = "Matricule")]
    public string? Matricule { get; set; }
}

public class UserListItemVm
{
    public string Id { get; set; } = string.Empty;
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Roles { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public bool MustChangePassword { get; set; }
}

public class AdminDashboardVm
{
    public int Total { get; set; }
    public int Actifs { get; set; }
    public int Desactives { get; set; }
    public Dictionary<string, int> ParRole { get; set; } = new();
    public List<UserListItemVm> DerniersComptes { get; set; } = new();
}

public class LoginVm
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public bool RememberMe { get; set; }
}

public class ForceChangePasswordVm
{
    [Required, DataType(DataType.Password), Display(Name = "Mot de passe actuel (temporaire)")]
    public string OldPassword { get; set; } = string.Empty;

    [Required, DataType(DataType.Password), Display(Name = "Nouveau mot de passe")]
    [MinLength(8)]
    public string NewPassword { get; set; } = string.Empty;

    [Required, DataType(DataType.Password), Display(Name = "Confirmer le nouveau mot de passe")]
    [Compare(nameof(NewPassword), ErrorMessage = "La confirmation ne correspond pas.")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
