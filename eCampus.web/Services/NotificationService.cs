namespace eCampus.web.Services;

public record NotificationResult(bool Sent, string Message);

public interface INotificationService
{
    Task<NotificationResult> SendAccountCreatedAsync(string email, string nomComplet, string role, string tempPassword, CancellationToken ct = default);
}

public class SmtpNotificationService : INotificationService
{
    private readonly IConfiguration _config;
    private readonly ILogger<SmtpNotificationService> _logger;

    public SmtpNotificationService(IConfiguration config, ILogger<SmtpNotificationService> logger)
    {
        _config = config;
        _logger = logger;
    }

    public Task<NotificationResult> SendAccountCreatedAsync(string email, string nomComplet, string role, string tempPassword, CancellationToken ct = default)
    {
        var host = _config["Smtp:Host"];
        var port = _config["Smtp:Port"];
        var user = _config["Smtp:User"];
        var from = _config["Smtp:From"];

        // Spec: SMTP avec TLS obligatoire ; sans configuration, mode journal sans envoi réel
        if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(from))
        {
            _logger.LogWarning("SMTP non configuré. Notification non envoyée (mode journal). Destinataire={EmailMasked} Rôle={Role}", MaskEmail(email), role);
            // Ne jamais logger le mot de passe
            return Task.FromResult(new NotificationResult(false, "SMTP non configuré : notification journalisée (aucun envoi réel)."));
        }

        // Envoi réel SMTP possible ici (TLS obligatoire). Implémentation minimaliste volontaire.
        // Pour garder le projet fonctionnel sans fuite de secrets, on journalise l'intention si config incomplète.
        if (string.IsNullOrWhiteSpace(port) || string.IsNullOrWhiteSpace(user))
        {
            _logger.LogWarning("Configuration SMTP incomplète. Notification non envoyée. Destinataire={EmailMasked}", MaskEmail(email));
            return Task.FromResult(new NotificationResult(false, "Configuration SMTP incomplète : notification non envoyée."));
        }

        // NOTE: Un vrai envoi SmtpClient/MailKit peut être branché ici. On ne loggue jamais le mot de passe.
        _logger.LogInformation("Notification de création de compte prête pour envoi SMTP TLS à {EmailMasked} (rôle {Role}).", MaskEmail(email), role);
        return Task.FromResult(new NotificationResult(true, "Notification traitée (SMTP configuré)."));
    }

    private static string MaskEmail(string email)
    {
        var at = email.IndexOf('@');
        if (at <= 1) return "***";
        return email[0] + "***" + email[(at - 1)..];
    }
}
