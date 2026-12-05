using eCampus.web.Common;
using eCampus.web.Models.EAcademie;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System.Security.Claims;

namespace eCampus.web.Infrastructure;

// Ajoute nos claims personnalisés à chaque construction du principal :
// connexion initiale et RefreshSignInAsync.
public class ApplicationUserClaimsPrincipalFactory
    : UserClaimsPrincipalFactory<ApplicationUser, IdentityRole>
{
    public ApplicationUserClaimsPrincipalFactory(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IOptions<IdentityOptions> options)
        : base(userManager, roleManager, options)
    {
    }

    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(ApplicationUser user)
    {
        var identite = await base.GenerateClaimsAsync(user);

        identite.AddClaim(new Claim(
            ClaimsUtilisateur.DoitChangerMotDePasse,
            user.DoitChangerMotDePasse ? "1" : "0"));

        return identite;
    }
}