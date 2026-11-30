using eCampus.web.Common;

namespace eCampus.web.Tests.Common;

public class ResultatTests
{
    [Fact]
    public void Ok_IndiqueLeSucces()
    {
        var resultat = Resultat.Ok();

        Assert.True(resultat.Succes);
        Assert.Null(resultat.MessageErreur);
    }

    [Fact]
    public void Echec_IndiqueLEchecAvecLeMessage()
    {
        var resultat = Resultat.Echec("La séance est introuvable");

        Assert.False(resultat.Succes);
        Assert.Equal("La séance est introuvable", resultat.MessageErreur);
        Assert.Single(resultat.Erreurs);
    }

    [Fact]
    public void Echec_PlusieursErreurs_GardeLaPremiereCommeMessagePrincipal()
    {
        var resultat = Resultat.Echec(new List<string> { "Erreur 1", "Erreur 2" });

        Assert.False(resultat.Succes);
        Assert.Equal("Erreur 1", resultat.MessageErreur);
        Assert.Equal(2, resultat.Erreurs.Count);
    }

    [Fact]
    public void OkAvecValeur_TransporteLaValeur()
    {
        var resultat = Resultat<int>.Ok(42);

        Assert.True(resultat.Succes);
        Assert.Equal(42, resultat.Valeur);
    }
}