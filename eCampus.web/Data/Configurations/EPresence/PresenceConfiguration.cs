using eCampus.web.Models.EPresence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace eCampus.web.Data.Configurations.EPresence;

public class PresenceConfiguration : IEntityTypeConfiguration<Presence>
{
    public void Configure(EntityTypeBuilder<Presence> builder)
    {
        builder.ToTable("Presences");
        builder.HasKey(p => p.Id);

        // RG11.9 : un seul enregistrement par appel et par étudiant
        builder.HasIndex(p => new { p.AppelSeanceId, p.EtudiantId }).IsUnique();
        builder.HasIndex(p => p.EtudiantId);

        builder.Property(p => p.Statut)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(p => p.Motif).HasMaxLength(500);

        builder.HasOne(p => p.AppelSeance)
            .WithMany(a => a.Presences)
            .HasForeignKey(p => p.AppelSeanceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(p => p.Etudiant)
            .WithMany()
            .HasForeignKey(p => p.EtudiantId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
