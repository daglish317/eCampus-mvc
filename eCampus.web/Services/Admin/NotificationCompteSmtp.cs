using System.Net;
using System.Net.Mail;
using eCampus.web.Common;

namespace eCampus.web.Services.Admin;

// Envoi réel des identifiants. Le mot de passe temporaire transite par TLS
// et n'est JAMAIS journalisé.
public class NotificationCompteSmtp : INotificationCompteService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<NotificationCompteSmtp> _logger;

    public NotificationCompteSmtp(
        IConfiguration configuration,
        ILogger<NotificationCompteSmtp> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<Resultat> EnvoyerIdentifiantsAsync(
        string destinataire, string prenom, string nom, string role, string motDePasseTemporaire)
    {
        var hote = _configuration["Email:Host"];
        var expediteur = _configuration["Email:From"];
        var utilisateur = _configuration["Email:User"];
        var motDePasseSmtp = _configuration["Email:Password"];
        var urlConnexion = _configuration["Email:UrlConnexion"] ?? "http://localhost:5073";

        if (string.IsNullOrWhiteSpace(hote) || string.IsNullOrWhiteSpace(expediteur))
            return Resultat.Echec("L'envoi d'email n'est pas configuré (Email:Host, Email:From).");

        if (!int.TryParse(_configuration["Email:Port"], out var port))
            port = 587;

        try
        {
            using var message = new MailMessage
            {
                From = new MailAddress(expediteur, "eCampus"),
                Subject = "Votre compte eCampus",
                Body = ConstruireCorps(prenom, nom, role, destinataire, motDePasseTemporaire, urlConnexion),
                IsBodyHtml = false
            };
            message.To.Add(destinataire);

            using var client = new SmtpClient(hote, port)
            {
                EnableSsl = true,
                Timeout = 10000,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false
            };

            if (!string.IsNullOrWhiteSpace(utilisateur))
                client.Credentials = new NetworkCredential(utilisateur, motDePasseSmtp);

            await client.SendMailAsync(message);

            // Ni le mot de passe, ni le contenu du message dans les logs
            _logger.LogInformation("Notification de création de compte envoyée. Rôle {Role}", role);

            return Resultat.Ok();
        }
        catch (Exception exception)
        {
            // Le message d'exception peut contenir des données de connexion : on ne le journalise pas tel quel
            _logger.LogError("Échec de l'envoi de la notification de compte. Rôle {Role}, type {Type}",
                role, exception.GetType().Name);

            return Resultat.Echec("L'email n'a pas pu être envoyé.");
        }
    }

    // Pure et testable : aucune dépendance réseau
    public static string ConstruireCorps(
        string prenom, string nom, string role,
        string email, string motDePasseTemporaire, string urlConnexion)
    {
        return $"""
            Bonjour {prenom} {nom},

            Un compte vient d'être créé pour vous sur la plateforme eCampus.

            Rôle attribué : {role}
            Identifiant de connexion : {email}
            Mot de passe temporaire : {motDePasseTemporaire}

            Connectez-vous ici : {urlConnexion}

            IMPORTANT : ce mot de passe est temporaire. Vous devrez obligatoirement
            le remplacer par un mot de passe personnel dès votre première connexion.
            Ne communiquez ce mot de passe à personne.

            — L'administration eCampus
            """;
    }
}