using eCampus.web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace eCampus.web.Data.Configurations;

public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        builder.Property(x => x.Nom).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Prenom).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Email).HasMaxLength(256);
        builder.HasIndex(x => x.NormalizedEmail).IsUnique(); // Identity also sets this, but explicit
    }
}

public class EnseignantConfiguration : IEntityTypeConfiguration<Enseignant>
{
    public void Configure(EntityTypeBuilder<Enseignant> builder)
    {
        builder.HasIndex(x => x.UserId).IsUnique();
        builder.HasOne(x => x.User)
            .WithOne(x => x.Enseignant)
            .HasForeignKey<Enseignant>(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class EtudiantConfiguration : IEntityTypeConfiguration<Etudiant>
{
    public void Configure(EntityTypeBuilder<Etudiant> builder)
    {
        builder.Property(x => x.Matricule).HasMaxLength(50).IsRequired();
        builder.HasIndex(x => x.Matricule).IsUnique();
        builder.HasIndex(x => x.UserId).IsUnique();
        builder.HasOne(x => x.User)
            .WithOne(x => x.Etudiant)
            .HasForeignKey<Etudiant>(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class AnneeAcademiqueConfiguration : IEntityTypeConfiguration<AnneeAcademique>
{
    public void Configure(EntityTypeBuilder<AnneeAcademique> builder)
    {
        builder.Property(x => x.Libelle).HasMaxLength(20).IsRequired();
        builder.HasIndex(x => x.Libelle).IsUnique();
        // Une seule année académique active à la fois (index unique partiel)
        builder.HasIndex(x => x.EstActive)
            .IsUnique()
            .HasFilter("[EstActive] = 1");
    }
}

public class SemestreConfiguration : IEntityTypeConfiguration<Semestre>
{
    public void Configure(EntityTypeBuilder<Semestre> builder)
    {
        builder.Property(x => x.Libelle).HasMaxLength(50).IsRequired();
        builder.HasIndex(x => new { x.AnneeAcademiqueId, x.Libelle }).IsUnique();
        builder.HasOne(x => x.AnneeAcademique)
            .WithMany(x => x.Semestres)
            .HasForeignKey(x => x.AnneeAcademiqueId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class NiveauConfiguration : IEntityTypeConfiguration<Niveau>
{
    public void Configure(EntityTypeBuilder<Niveau> builder)
    {
        builder.Property(x => x.Libelle).HasMaxLength(50).IsRequired();
        builder.HasIndex(x => x.Libelle).IsUnique();
    }
}

public class ClasseConfiguration : IEntityTypeConfiguration<Classe>
{
    public void Configure(EntityTypeBuilder<Classe> builder)
    {
        builder.Property(x => x.Libelle).HasMaxLength(50).IsRequired();
        builder.HasIndex(x => new { x.NiveauId, x.Libelle }).IsUnique();
        builder.HasOne(x => x.Niveau)
            .WithMany(x => x.Classes)
            .HasForeignKey(x => x.NiveauId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class MatiereConfiguration : IEntityTypeConfiguration<Matiere>
{
    public void Configure(EntityTypeBuilder<Matiere> builder)
    {
        builder.Property(x => x.Code).HasMaxLength(30).IsRequired();
        builder.Property(x => x.Libelle).HasMaxLength(200).IsRequired();
        builder.HasIndex(x => x.Code).IsUnique();
    }
}

public class ProgrammeConfiguration : IEntityTypeConfiguration<Programme>
{
    public void Configure(EntityTypeBuilder<Programme> builder)
    {
        builder.Property(x => x.Code).HasMaxLength(50);
        builder.HasIndex(x => new { x.MatiereId, x.NiveauId, x.SemestreId, x.AnneeAcademiqueId }).IsUnique();
        builder.HasOne(x => x.Matiere).WithMany().HasForeignKey(x => x.MatiereId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Niveau).WithMany().HasForeignKey(x => x.NiveauId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Semestre).WithMany().HasForeignKey(x => x.SemestreId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.AnneeAcademique).WithMany().HasForeignKey(x => x.AnneeAcademiqueId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class InscriptionConfiguration : IEntityTypeConfiguration<Inscription>
{
    public void Configure(EntityTypeBuilder<Inscription> builder)
    {
        builder.HasIndex(x => new { x.EtudiantId, x.AnneeAcademiqueId }).IsUnique();
        builder.HasOne(x => x.Etudiant).WithMany(x => x.Inscriptions).HasForeignKey(x => x.EtudiantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Classe).WithMany(x => x.Inscriptions).HasForeignKey(x => x.ClasseId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.AnneeAcademique).WithMany(x => x.Inscriptions).HasForeignKey(x => x.AnneeAcademiqueId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class AffectationEnseignantConfiguration : IEntityTypeConfiguration<AffectationEnseignant>
{
    public void Configure(EntityTypeBuilder<AffectationEnseignant> builder)
    {
        builder.HasOne(x => x.Enseignant).WithMany(x => x.Affectations).HasForeignKey(x => x.EnseignantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Programme).WithMany(x => x.Affectations).HasForeignKey(x => x.ProgrammeId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.EnseignantId, x.ProgrammeId, x.DateDebut });
        // Une seule affectation active (DateFin null) par enseignant+programme
        builder.HasIndex(x => new { x.EnseignantId, x.ProgrammeId })
            .IsUnique()
            .HasFilter("[DateFin] IS NULL");
    }
}

public class ProgrammeHebdomadaireConfiguration : IEntityTypeConfiguration<ProgrammeHebdomadaire>
{
    public void Configure(EntityTypeBuilder<ProgrammeHebdomadaire> builder)
    {
        builder.HasOne(x => x.Programme).WithMany(x => x.ProgrammesHebdomadaires).HasForeignKey(x => x.ProgrammeId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.PubliePar).WithMany().HasForeignKey(x => x.PublieParUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.ProgrammeId, x.SemaineDebut, x.SemaineFin }).IsUnique();
    }
}

public class SeanceConfiguration : IEntityTypeConfiguration<Seance>
{
    public void Configure(EntityTypeBuilder<Seance> builder)
    {
        builder.Property(x => x.Salle).HasMaxLength(100).IsRequired();
        builder.HasOne(x => x.ProgrammeHebdomadaire).WithMany(x => x.Seances).HasForeignKey(x => x.ProgrammeHebdomadaireId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Enseignant).WithMany().HasForeignKey(x => x.EnseignantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.PubliePar).WithMany().HasForeignKey(x => x.PublieParUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.ProgrammeHebdomadaireId, x.DateSeance, x.HeureDebut, x.EnseignantId });
    }
}
