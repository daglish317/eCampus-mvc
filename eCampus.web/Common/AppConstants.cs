namespace eCampus.web.Common;

public static class AppConstants
{
    public const string AllowedEmailDomain = "@saintjeaningenieur.org";
    public const string DefaultTempPassword = "ChangeMe!123"; // only for seed/dev fallback; real temp password is chosen by admin
    public const string MustChangePasswordClaim = "must_change_password";
    public const string ForceChangePasswordPath = "/Account/ChangePasswordObligatoire";
    public const string LoginPath = "/Account/Login";
    public const string LogoutPath = "/Account/Logout";
    public const string AccessDeniedPath = "/Account/AccessDenied";

    public const int SeuilAlerteAbsenceHeures = 15;
}
