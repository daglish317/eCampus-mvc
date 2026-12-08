using eCampus.web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace eCampus.web.Data.Configurations;

public class CahierTexteConfiguration : IEntityTypeConfiguration<CahierTexte>
{
    public void Configure(EntityTypeBuilder<CahierTexte> builder)
    {
        builder.HasIndex(x => x.ProgrammeId).IsUnique(); // Un seul cahier par programme
        builder.HasOne(x => x.Programme)
            .WithOne(x => x.CahierTexte)
            .HasForeignKey<CahierTexte>(x => x.ProgrammeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class EntreeCahierTexteConfiguration : IEntityTypeConfiguration<EntreeCahierTexte>
{
    public void Configure(EntityTypeBuilder<EntreeCahierTexte> builder)
    {
        builder.HasIndex(x => x.SeanceId).IsUnique(); // Une seule entrée par séance
        builder.Property(x => x.ContenuEnseigne).HasMaxLength(4000);
        builder.Property(x => x.ActivitesRealisees).HasMaxLength(4000);
        builder.Property(x => x.ActivitesPrevues).HasMaxLength(4000);

        builder.HasOne(x => x.CahierTexte)
            .WithMany(x => x.Entrees)
            .HasForeignKey(x => x.CahierTexteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Seance)
            .WithOne(x => x.EntreeCahier)
            .HasForeignKey<EntreeCahierTexte>(x => x.SeanceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.AuteurEnseignant)
            .WithMany()
            .HasForeignKey(x => x.AuteurEnseignantId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class DecisionCahierTexteConfiguration : IEntityTypeConfiguration<DecisionCahierTexte>
{
    public void Configure(EntityTypeBuilder<DecisionCahierTexte> builder)
    {
        builder.Property(x => x.Commentaire).HasMaxLength(2000);
        builder.HasOne(x => x.EntreeCahierTexte)
            .WithMany(x => x.Decisions)
            .HasForeignKey(x => x.EntreeCahierTexteId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Auteur)
            .WithMany()
            .HasForeignKey(x => x.AuteurUserId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.EntreeCahierTexteId, x.DateDecisionUtc });
    }
}

public class FeuillePresenceConfiguration : IEntityTypeConfiguration<FeuillePresence>
{
    public void Configure(EntityTypeBuilder<FeuillePresence> builder)
    {
        builder.HasIndex(x => new { x.SeanceId, x.EtudiantId }).IsUnique(); // Un seul enregistrement par séance/étudiant
        builder.HasOne(x => x.Seance).WithMany(x => x.FeuillesPresence).HasForeignKey(x => x.SeanceId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Etudiant).WithMany().HasForeignKey(x => x.EtudiantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.EnregistrePar).WithMany().HasForeignKey(x => x.EnregistreParUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.ModifiePar).WithMany().HasForeignKey(x => x.ModifieParUserId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class CorrectionPresenceConfiguration : IEntityTypeConfiguration<CorrectionPresence>
{
    public void Configure(EntityTypeBuilder<CorrectionPresence> builder)
    {
        builder.HasOne(x => x.FeuillePresence).WithMany(x => x.Corrections).HasForeignKey(x => x.FeuillePresenceId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Auteur).WithMany().HasForeignKey(x => x.AuteurUserId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(x => x.Motif).HasMaxLength(1000);
        builder.HasIndex(x => new { x.FeuillePresenceId, x.DateCorrectionUtc });
    }
}

public class AlerteAbsenceConfiguration : IEntityTypeConfiguration<AlerteAbsence>
{
    public void Configure(EntityTypeBuilder<AlerteAbsence> builder)
    {
        // Une seule alerte par étudiant (par année) - spec: "Générée une seule fois par étudiant"
        builder.HasIndex(x => new { x.EtudiantId, x.AnneeAcademiqueId }).IsUnique();
        builder.HasOne(x => x.Etudiant).WithMany().HasForeignKey(x => x.EtudiantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.AnneeAcademique).WithMany().HasForeignKey(x => x.AnneeAcademiqueId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class AnnonceConfiguration : IEntityTypeConfiguration<Annonce>
{
    public void Configure(EntityTypeBuilder<Annonce> builder)
    {
        builder.Property(x => x.Titre).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Contenu).HasMaxLength(5000).IsRequired();
        builder.HasOne(x => x.Auteur).WithMany().HasForeignKey(x => x.AuteurUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => x.PublieeLeUtc);
    }
}
