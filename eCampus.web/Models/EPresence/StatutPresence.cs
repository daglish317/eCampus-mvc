namespace eCampus.web.Models.EPresence;

// Statut d'un étudiant lors d'une séance.
// "Non renseigné" n'existe pas ici : c'est l'absence d'enregistrement.
public enum StatutPresence
{
    Present = 1,
    Absent = 2
}
