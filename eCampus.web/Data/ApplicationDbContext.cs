using eCampus.web.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace eCampus.web.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Enseignant> Enseignants => Set<Enseignant>();
    public DbSet<Etudiant> Etudiants => Set<Etudiant>();
    public DbSet<AnneeAcademique> AnneesAcademiques => Set<AnneeAcademique>();
    public DbSet<Semestre> Semestres => Set<Semestre>();
    public DbSet<Niveau> Niveaux => Set<Niveau>();
    public DbSet<Classe> Classes => Set<Classe>();
    public DbSet<Matiere> Matieres => Set<Matiere>();
    public DbSet<Programme> Programmes => Set<Programme>();
    public DbSet<Inscription> Inscriptions => Set<Inscription>();
    public DbSet<AffectationEnseignant> AffectationsEnseignants => Set<AffectationEnseignant>();
    public DbSet<ProgrammeHebdomadaire> ProgrammesHebdomadaires => Set<ProgrammeHebdomadaire>();
    public DbSet<Seance> Seances => Set<Seance>();
    public DbSet<CahierTexte> CahiersTextes => Set<CahierTexte>();
    public DbSet<EntreeCahierTexte> EntreesCahiersTextes => Set<EntreeCahierTexte>();
    public DbSet<DecisionCahierTexte> DecisionsCahiersTextes => Set<DecisionCahierTexte>();
    public DbSet<FeuillePresence> FeuillesPresence => Set<FeuillePresence>();
    public DbSet<CorrectionPresence> CorrectionsPresence => Set<CorrectionPresence>();
    public DbSet<AlerteAbsence> AlertesAbsence => Set<AlerteAbsence>();
    public DbSet<Annonce> Annonces => Set<Annonce>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // IMPORTANT (spec): chargement automatique des configurations EF
        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}
