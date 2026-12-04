using eCampus.web.Common;

namespace eCampus.web.Services.Admin;

// Implémentation de développement : aucun email réel n'est envoyé.
// Le mot de passe n'est volontairement jamais écrit dans les logs.
public class NotificationCompteJournal : INotificationCompteService
{
    private readonly ILogger<NotificationCompteJournal> _logger;

    public NotificationCompteJournal(ILogger<NotificationCompteJournal> logger)
    {
        _logger = logger;
    }

    public Task<Resultat> EnvoyerIdentifiantsAsync(
        string destinataire, string prenom, string nom, string role, string motDePasseTemporaire)
    {
        _logger.LogInformation(
            "Notification de création de compte simulée pour {Destinataire} avec le rôle {Role}. " +
            "Aucun email réel envoyé en environnement de développement.",
            destinataire, role);

        return Task.FromResult(Resultat.Ok());
    }
}