using eCampus.web.Data;
using eCampus.web.Models;
using Microsoft.EntityFrameworkCore;

namespace eCampus.web.Services;

public interface IBabillardService
{
    Task<List<Annonce>> GetAllAsync();
    Task<ServiceResult> PublierAsync(string titre, string contenu, string auteurUserId);
    Task<ServiceResult> SupprimerAsync(int id);
}

public class BabillardService : IBabillardService
{
    private readonly ApplicationDbContext _db;
    public BabillardService(ApplicationDbContext db) => _db = db;

    public Task<List<Annonce>> GetAllAsync() =>
        _db.Annonces.Include(a => a.Auteur)
            .OrderByDescending(a => a.PublieeLeUtc)
            .ToListAsync();

    public async Task<ServiceResult> PublierAsync(string titre, string contenu, string auteurUserId)
    {
        if (string.IsNullOrWhiteSpace(titre)) return new(false, "Le titre est obligatoire.");
        if (string.IsNullOrWhiteSpace(contenu)) return new(false, "Le contenu est obligatoire.");
        _db.Annonces.Add(new Annonce
        {
            Titre = titre.Trim(),
            Contenu = contenu.Trim(),
            AuteurUserId = auteurUserId,
            PublieeLeUtc = DateTime.UtcNow
        });
        await _db.SaveChangesAsync();
        return new(true);
    }

    public async Task<ServiceResult> SupprimerAsync(int id)
    {
        var a = await _db.Annonces.FindAsync(id);
        if (a == null) return new(false, "Annonce introuvable.");
        _db.Annonces.Remove(a);
        await _db.SaveChangesAsync();
        return new(true);
    }
}
