using eCampus.web.Common;
using eCampus.web.Services.Admin;

namespace eCampus.web.Tests.Infrastructure;

// Faux service de notification : enregistre les appels sans jamais stocker le mot de passe
public class NotificationCompteSpy : INotificationCompteService
{
    public List<(string Destinataire, string Role)> Appels { get; } = [];

    public bool DoitEchouer { get; set; }

    public Task<Resultat> EnvoyerIdentifiantsAsync(
        string destinataire, string prenom, string nom, string role, string motDePasseTemporaire)
    {
        if (DoitEchouer)
            return Task.FromResult(Resultat.Echec("Envoi impossible."));

        Appels.Add((destinataire, role));
        return Task.FromResult(Resultat.Ok());
    }
}