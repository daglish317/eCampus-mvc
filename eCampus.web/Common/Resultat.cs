namespace eCampus.web.Common;

// Résultat d'une opération métier : succès ou échec avec les raisons
public class Resultat
{
    public bool Succes { get; init; }

    public string? MessageErreur { get; init; }

    public IReadOnlyList<string> Erreurs { get; init; } = [];

    // Succès partiel : l'opération a réussi mais un point mérite attention
    public string? Avertissement { get; init; }

    public static Resultat Ok() => new() { Succes = true };

    public static Resultat OkAvecAvertissement(string avertissement)
        => new() { Succes = true, Avertissement = avertissement };

    public static Resultat Echec(string erreur) => new()
    {
        Succes = false,
        MessageErreur = erreur,
        Erreurs = [erreur]
    };

    public static Resultat Echec(IReadOnlyList<string> erreurs) => new()
    {
        Succes = false,
        MessageErreur = erreurs.Count > 0 ? erreurs[0] : "Une erreur est survenue",
        Erreurs = erreurs
    };
}

// Version avec une valeur à transporter
public class Resultat<T> : Resultat
{
    public T? Valeur { get; init; }

    public static Resultat<T> Ok(T valeur) => new() { Succes = true, Valeur = valeur };

    public static Resultat<T> OkAvecAvertissement(T valeur, string avertissement)
        => new() { Succes = true, Valeur = valeur, Avertissement = avertissement };

    public new static Resultat<T> Echec(string erreur) => new()
    {
        Succes = false,
        MessageErreur = erreur,
        Erreurs = [erreur]
    };

    public new static Resultat<T> Echec(IReadOnlyList<string> erreurs) => new()
    {
        Succes = false,
        MessageErreur = erreurs.Count > 0 ? erreurs[0] : "Une erreur est survenue",
        Erreurs = erreurs
    };
}