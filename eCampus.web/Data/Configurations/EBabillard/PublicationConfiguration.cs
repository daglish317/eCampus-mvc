using eCampus.web.Models.EBabillard;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace eCampus.web.Data.Configurations.EBabillard;

public class PublicationConfiguration : IEntityTypeConfiguration<Publication>
{
    public void Configure(EntityTypeBuilder<Publication> builder)
    {
        builder.ToTable("Publications");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Titre).IsRequired().HasMaxLength(200);
        builder.Property(p => p.Description).HasMaxLength(2000);
        builder.Property(p => p.NomFichier).IsRequired().HasMaxLength(255);
        builder.Property(p => p.CheminFichier).IsRequired().HasMaxLength(500);
        builder.Property(p => p.ProfilCible).HasMaxLength(50);

        // Index pour la consultation filtrée par cible
        builder.HasIndex(p => p.ClasseId);
        builder.HasIndex(p => p.MatiereId);
        builder.HasIndex(p => p.ProgrammeId);
        builder.HasIndex(p => p.DatePublication);

        builder.HasOne(p => p.Auteur)
            .WithMany()
            .HasForeignKey(p => p.AuteurId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Classe)
            .WithMany()
            .HasForeignKey(p => p.ClasseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Matiere)
            .WithMany()
            .HasForeignKey(p => p.MatiereId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Programme)
            .WithMany()
            .HasForeignKey(p => p.ProgrammeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
