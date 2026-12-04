using eCampus.web.Common;

namespace eCampus.web.Middleware;

// Tant que le mot de passe temporaire n'a pas été remplacé, l'utilisateur
// n'accède à rien d'autre qu'à la page de changement et à la déconnexion.
public class MotDePasseTemporaireMiddleware
{
    private readonly RequestDelegate _suivant;

    // Chemins autorisés malgré l'obligation. Sans eux : boucle de redirection infinie.
    private static readonly string[] CheminsAutorises =
    [
        "/Profil/ChangerMotDePasse",
        "/Identity/Account/Logout"
    ];

    public MotDePasseTemporaireMiddleware(RequestDelegate suivant)
    {
        _suivant = suivant;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (DoitChanger(context) && !EstAutorise(context.Request.Path))
        {
            context.Response.Redirect("/Profil/ChangerMotDePasse");
            return;
        }

        await _suivant(context);
    }

    private static bool DoitChanger(HttpContext context)
        => context.User.Identity?.IsAuthenticated == true
           && context.User.FindFirst(ClaimsUtilisateur.DoitChangerMotDePasse)?.Value == "1";

    private static bool EstAutorise(PathString chemin)
        => CheminsAutorises.Any(autorise =>
            chemin.StartsWithSegments(autorise, StringComparison.OrdinalIgnoreCase));
}