using eCampus.web.Common;
using eCampus.web.Data;
using eCampus.web.Models.ETextBook;
using Microsoft.EntityFrameworkCore;

namespace eCampus.web.Services.ETextBook;

public class CahierTexteService
{
    private readonly ApplicationDbContext _context;

    public CahierTexteService(ApplicationDbContext context)
    {
        _context = context;
    }

    // RG07.1 et RG07.2 : retourne le cahier du programme, en le créant s'il n'existe pas encore.
    // Méthode idempotente : plusieurs appels ne créent qu'un seul cahier.
    public async Task<Resultat<CahierTexte>> ObtenirOuCreerAsync(int programmeId)
    {
        // 1. Le programme doit exister
        var programmeExiste = await _context.Programmes.AnyAsync(p => p.Id == programmeId);
        if (!programmeExiste)
            return Resultat<CahierTexte>.Echec($"Le programme {programmeId} est introuvable.");

        // 2. Si le cahier existe déjà, on le retourne sans rien écrire
        var cahier = await _context.CahiersTexte
            .FirstOrDefaultAsync(c => c.ProgrammeId == programmeId);

        if (cahier != null)
            return Resultat<CahierTexte>.Ok(cahier);

        // 3. Sinon on le crée
        var nouveau = new CahierTexte { ProgrammeId = programmeId };
        _context.CahiersTexte.Add(nouveau);

        try
        {
            await _context.SaveChangesAsync();
            return Resultat<CahierTexte>.Ok(nouveau);
        }
        catch (DbUpdateException)
        {
            // L'index unique a refusé le doublon : un autre appel a créé le cahier entre-temps.
            // On retire l'entité rejetée du suivi, puis on relit le cahier réellement en base.
            _context.Entry(nouveau).State = EntityState.Detached;

            cahier = await _context.CahiersTexte
                .FirstOrDefaultAsync(c => c.ProgrammeId == programmeId);

            return cahier != null
                ? Resultat<CahierTexte>.Ok(cahier)
                : Resultat<CahierTexte>.Echec("La création du cahier de texte a échoué.");
        }
    }

    // Lecture seule : ne crée jamais de cahier
    public async Task<CahierTexte?> ObtenirParProgrammeAsync(int programmeId)
        => await _context.CahiersTexte
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.ProgrammeId == programmeId);
}