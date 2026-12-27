using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RessourcesHumaines.Models;

namespace RessourcesHumaines.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Departement> Departements => Set<Departement>();
        public DbSet<Employe> Employes => Set<Employe>();
        public DbSet<Conge> Conges => Set<Conge>();
        public DbSet<Document> Documents => Set<Document>();
        public DbSet<DemandeAttestation> DemandesAttestation => Set<DemandeAttestation>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Departement>(e =>
            {
                e.ToTable("Departement");
                e.HasIndex(d => d.Nom).IsUnique();
            });

            builder.Entity<Employe>(e =>
            {
                e.ToTable("Employe");
                e.HasIndex(x => x.Email).IsUnique();

                // Departement 1 → N Employe (suppression bloquée si le département a des employés)
                e.HasOne(x => x.Departement)
                 .WithMany(d => d.Employes)
                 .HasForeignKey(x => x.DepartementId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<Conge>(e =>
            {
                e.ToTable("Conge");
                e.Property(x => x.Type).HasConversion<string>().HasMaxLength(30);
                e.Property(x => x.Statut).HasConversion<string>().HasMaxLength(20);

                // Employe 1 → N Conge
                e.HasOne(x => x.Employe)
                 .WithMany(emp => emp.Conges)
                 .HasForeignKey(x => x.EmployeId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<Document>(e =>
            {
                e.ToTable("Document");
                e.Property(x => x.Type).HasConversion<string>().HasMaxLength(20);

                // Employe 1 → N Document
                e.HasOne(x => x.Employe)
                 .WithMany(emp => emp.Documents)
                 .HasForeignKey(x => x.EmployeId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<DemandeAttestation>(e =>
            {
                e.ToTable("DemandeAttestation");
                e.Property(x => x.Type).HasConversion<string>().HasMaxLength(20);
                e.Property(x => x.Statut).HasConversion<string>().HasMaxLength(20);

                // Employe 1 → N DemandeAttestation
                e.HasOne(x => x.Employe)
                 .WithMany(emp => emp.DemandesAttestation)
                 .HasForeignKey(x => x.EmployeId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            // Utilisateur 1 → 1 Employe
            builder.Entity<ApplicationUser>(e =>
            {
                e.HasOne(u => u.Employe)
                 .WithOne()
                 .HasForeignKey<ApplicationUser>(u => u.EmployeId)
                 .OnDelete(DeleteBehavior.SetNull);
            });
        }
    }
}
