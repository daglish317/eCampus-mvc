using System.Net;
using System.Net.Mail;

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

    public async Task<NotificationResult> SendAccountCreatedAsync(string email, string nomComplet, string role, string tempPassword, CancellationToken ct = default)
    {
        var host = _config["Smtp:Host"];
        var portStr = _config["Smtp:Port"];
        var user = _config["Smtp:User"];
        var password = _config["Smtp:Password"];
        var from = _config["Smtp:From"];

        // Spec: SMTP avec TLS obligatoire ; sans configuration, mode journal sans envoi réel
        if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(from))
        {
            _logger.LogWarning("SMTP non configuré. Notification non envoyée (mode journal). Destinataire={EmailMasked} Rôle={Role}", MaskEmail(email), role);
            // Ne jamais logger le mot de passe
            return new NotificationResult(false, "SMTP non configuré : notification journalisée (aucun envoi réel).");
        }

        if (string.IsNullOrWhiteSpace(portStr) || !int.TryParse(portStr, out var port) || string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(password))
        {
            _logger.LogWarning("Configuration SMTP incomplète. Notification non envoyée. Destinataire={EmailMasked}", MaskEmail(email));
            return new NotificationResult(false, "Configuration SMTP incomplète : notification non envoyée.");
        }

        try
        {
            using var message = new MailMessage
            {
                From = new MailAddress(from, "eCampus"),
                Subject = "Création de votre compte eCampus",
                Body =
                    $"Bonjour {nomComplet},\n\n" +
                    $"Votre compte eCampus ({role}) a été créé.\n" +
                    $"Identifiant : {email}\n" +
                    $"Mot de passe initial : {tempPassword}\n\n" +
                    "Lors de votre première connexion, vous devrez changer ce mot de passe.\n\n" +
                    "Cordialement,\nAdministration eCampus",
                IsBodyHtml = false
            };
            message.To.Add(new MailAddress(email, nomComplet));

            using var client = new SmtpClient(host, port)
            {
                EnableSsl = true, // TLS obligatoire
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(user, password),
                Timeout = 15000
            };

            await client.SendMailAsync(message, ct);
            _logger.LogInformation("Notification de création de compte envoyée par SMTP TLS à {EmailMasked} (rôle {Role}).", MaskEmail(email), role);
            return new NotificationResult(true, "Notification envoyée.");
        }
        catch (Exception ex)
        {
            // Ne jamais logger le mot de passe
            _logger.LogWarning(ex, "Echec d'envoi SMTP. Destinataire={EmailMasked} Rôle={Role}", MaskEmail(email), role);
            return new NotificationResult(false, "Échec d'envoi SMTP : notification non envoyée.");
        }
    }

    private static string MaskEmail(string email)
    {
        var at = email.IndexOf('@');
        if (at <= 1) return "***";
        return email[0] + "***" + email[(at - 1)..];
    }
}
