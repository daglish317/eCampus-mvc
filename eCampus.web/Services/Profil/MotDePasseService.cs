using eCampus.web.Common;
using eCampus.web.Models.EAcademie;
using Microsoft.AspNetCore.Identity;

namespace eCampus.web.Services.Profil;

public class MotDePasseService
{
    private readonly UserManager<ApplicationUser> _userManager;

    public MotDePasseService(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    // Remplace le mot de passe temporaire et lève l'obligation.
    // Le rafraîchissement du cookie reste au contrôleur : c'est une préoccupation HTTP.
    public async Task<Resultat> ChangerAsync(
        string userId, string motDePasseActuel, string nouveau, string confirmation)
    {
        if (string.IsNullOrWhiteSpace(nouveau))
            return Resultat.Echec("Le nouveau mot de passe est obligatoire.");

        if (nouveau != confirmation)
            return Resultat.Echec("La confirmation ne correspond pas au nouveau mot de passe.");

        if (nouveau == motDePasseActuel)
            return Resultat.Echec("Le nouveau mot de passe doit être différent du mot de passe temporaire.");

        var utilisateur = await _userManager.FindByIdAsync(userId);
        if (utilisateur is null)
            return Resultat.Echec("Le compte est introuvable.");

        // Identity vérifie le mot de passe actuel, la complexité du nouveau, et hashe.
        var changement = await _userManager.ChangePasswordAsync(utilisateur, motDePasseActuel, nouveau);
        if (!changement.Succeeded)
            return Resultat.Echec(changement.Errors.Select(e => e.Description).ToList());

        utilisateur.DoitChangerMotDePasse = false;

        var miseAJour = await _userManager.UpdateAsync(utilisateur);
        if (!miseAJour.Succeeded)
            return Resultat.Echec(
                "Le mot de passe a été modifié, mais l'obligation n'a pas pu être levée. Réessayez avec votre nouveau mot de passe.");

        return Resultat.Ok();
    }
}