namespace eCampus.web.Common;

// Résultat d'une opération métier : succès ou échec avec les raisons
public class Resultat
{
    public bool Succes { get; init; }

    // Message principal d'erreur (le plus pertinent à afficher)
    public string? MessageErreur { get; init; }

    // Toutes les erreurs s'il y en a plusieurs (validation de formulaire par exemple)
    public IReadOnlyList<string> Erreurs { get; init; } = [];

    public static Resultat Ok() => new() { Succes = true };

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

// Version avec une valeur à transporter (ex: l'identifiant d'une entité créée)
public class Resultat<T> : Resultat
{
    public T? Valeur { get; init; }

    public static Resultat<T> Ok(T valeur) => new() { Succes = true, Valeur = valeur };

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