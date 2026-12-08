using eCampus.web.Common;
using eCampus.web.Data;
using eCampus.web.Models.EAcademie;
using eCampus.web.Models.ETextBook;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace eCampus.web.Services.ETextBook;

public class DecisionCahierService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public DecisionCahierService(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // Valide une entrée soumise. Le commentaire est facultatif.
    public async Task<Resultat> ValiderAsync(int entreeId, string applicationUserId)
    {
        var controle = await VerifierDecisionAsync(entreeId, applicationUserId);
        if (!controle.Succes)
            return controle;

        var entree = controle.Valeur!;

        // La décision et le changement de statut doivent être atomiques
        await using var transaction = await _context.Database.BeginTransactionAsync();

        _context.DecisionsCahier.Add(new DecisionCahier
        {
            EntreeCahierId = entreeId,
            ApplicationUserId = applicationUserId,
            Decision = TypeDecisionCahier.Validation,
            Commentaire = null,
            DateDecision = DateTime.UtcNow
        });

        entree.Statut = StatutCahier.Valide;

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return Resultat.Ok();
    }

    // Retourne une entrée pour correction. Le commentaire est obligatoire (RG10.4).
    public async Task<Resultat> RetournerAsync(int entreeId, string applicationUserId, string commentaire)
    {
        if (string.IsNullOrWhiteSpace(commentaire))
            return Resultat.Echec("Un commentaire est obligatoire pour retourner une entrée.");

        var controle = await VerifierDecisionAsync(entreeId, applicationUserId);
        if (!controle.Succes)
            return controle;

        var entree = controle.Valeur!;

        await using var transaction = await _context.Database.BeginTransactionAsync();

        _context.DecisionsCahier.Add(new DecisionCahier
        {
            EntreeCahierId = entreeId,
            ApplicationUserId = applicationUserId,
            Decision = TypeDecisionCahier.RetourCorrection,
            Commentaire = commentaire.Trim(),
            DateDecision = DateTime.UtcNow
        });

        entree.Statut = StatutCahier.Retourne;

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return Resultat.Ok();
    }

    // Contrôles communs aux deux décisions
    private async Task<Resultat<EntreeCahier>> VerifierDecisionAsync(int entreeId, string applicationUserId)
    {
        var entree = await _context.EntreesCahier.FirstOrDefaultAsync(e => e.Id == entreeId);
        if (entree is null)
            return Resultat<EntreeCahier>.Echec("L'entrée de cahier est introuvable.");

        var utilisateur = await _userManager.FindByIdAsync(applicationUserId);
        if (utilisateur is null)
            return Resultat<EntreeCahier>.Echec("Utilisateur introuvable.");

        // RG10.2 : seul le responsable pédagogique décide
        if (!await _userManager.IsInRoleAsync(utilisateur, Roles.ResponsablePedagogique))
            return Resultat<EntreeCahier>.Echec("Seul le responsable pédagogique peut statuer sur une entrée.");

        // Seule une entrée soumise peut faire l'objet d'une décision
        if (entree.Statut != StatutCahier.EnAttente)
            return Resultat<EntreeCahier>.Echec("Seule une entrée soumise peut être validée ou retournée.");

        return Resultat<EntreeCahier>.Ok(entree);
    }
}