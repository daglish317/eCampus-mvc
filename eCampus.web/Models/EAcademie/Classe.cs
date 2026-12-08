namespace eCampus.web.Models;

public class Classe
{
    public int Id { get; set; }
    public string Libelle { get; set; } = string.Empty;
    public int NiveauId { get; set; }
    public Niveau Niveau { get; set; } = null!;

    public ICollection<Inscription> Inscriptions { get; set; } = new List<Inscription>();
}
