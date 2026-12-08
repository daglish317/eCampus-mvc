namespace eCampus.web.Models;

public class Niveau
{
    public int Id { get; set; }
    public string Libelle { get; set; } = string.Empty;
    public ICollection<Classe> Classes { get; set; } = new List<Classe>();
}
