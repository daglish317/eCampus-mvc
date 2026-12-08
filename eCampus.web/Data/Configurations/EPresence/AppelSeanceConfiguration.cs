using eCampus.web.Models.EPresence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace eCampus.web.Data.Configurations.EPresence;

public class AppelSeanceConfiguration : IEntityTypeConfiguration<AppelSeance>
{
    public void Configure(EntityTypeBuilder<AppelSeance> builder)
    {
        builder.ToTable("AppelsSeance");
        builder.HasKey(a => a.Id);

        // Un seul appel par séance (RG11.1)
        builder.HasIndex(a => a.SeanceId).IsUnique();
        builder.HasIndex(a => a.EnseignantId);

        // Relation 1:1 avec la séance, sans navigation inverse sur Seance
        builder.HasOne(a => a.Seance)
            .WithOne()
            .HasForeignKey<AppelSeance>(a => a.SeanceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.Enseignant)
            .WithMany()
            .HasForeignKey(a => a.EnseignantId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
