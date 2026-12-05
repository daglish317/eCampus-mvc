using eCampus.web.Services.Admin;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;

namespace eCampus.web.Tests.Services.Admin;

public class NotificationCompteTests
{
    private static IConfiguration ConfigurationVide()
        => new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>()).Build();

    [Fact]
    public async Task Smtp_NonConfigure_EchoueProprementSansException()
    {
        var service = new NotificationCompteSmtp(
            ConfigurationVide(), NullLogger<NotificationCompteSmtp>.Instance);

        var resultat = await service.EnvoyerIdentifiantsAsync(
            "user@saintjeaningenieur.org", "Mamadou", "Diallo", "Enseignant", "Temporaire@2026!");

        Assert.False(resultat.Succes);
        Assert.Contains("configuré", resultat.MessageErreur);
    }

    [Fact]
    public void Corps_ContientLesIdentifiantsEtLInstructionDeChangement()
    {
        var corps = NotificationCompteSmtp.ConstruireCorps(
            "Mamadou", "Diallo", "Enseignant",
            "mamadou@saintjeaningenieur.org", "Temporaire@2026!", "http://localhost:5073");

        Assert.Contains("mamadou@saintjeaningenieur.org", corps);
        Assert.Contains("Temporaire@2026!", corps);
        Assert.Contains("Enseignant", corps);
        Assert.Contains("http://localhost:5073", corps);
        Assert.Contains("temporaire", corps, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("remplacer", corps, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Corps_NeDivulguePasLeMotDePasseDansUnAutreChamp()
    {
        var corps = NotificationCompteSmtp.ConstruireCorps(
            "Mamadou", "Diallo", "Enseignant",
            "mamadou@saintjeaningenieur.org", "Temporaire@2026!", "http://localhost:5073");

        // Le mot de passe n'apparaît qu'une fois : pas de répétition inutile
        var occurrences = corps.Split("Temporaire@2026!").Length - 1;
        Assert.Equal(1, occurrences);
    }
}