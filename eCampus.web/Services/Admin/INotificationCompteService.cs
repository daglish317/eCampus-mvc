using eCampus.web.Common;

namespace eCampus.web.Services.Admin;

public interface INotificationCompteService
{
    // Notifie l'utilisateur de la création de son compte.
    // Le mot de passe temporaire ne doit jamais être journalisé.
    Task<Resultat> EnvoyerIdentifiantsAsync(
        string destinataire,
        string prenom,
        string nom,
        string role,
        string motDePasseTemporaire);
}