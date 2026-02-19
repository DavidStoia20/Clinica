using Clinica.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Clinica.Data
{
    /// <summary>
    /// The Entity Framework database context for the Clinica application.
    /// </summary>
    public class ApplicationDbContext : IdentityDbContext<User>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Pacienti> Pacienti { get; set; } = default!;
        public DbSet<Doctor> Doctors { get; set; } = default!;
        public DbSet<Specialization> Specializations { get; set; } = default!;
        public DbSet<Appointment> Appointments { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Doctor-Specialization relationship
            modelBuilder.Entity<Doctor>()
                .HasOne(d => d.Specialization)
                .WithMany()
                .HasForeignKey(d => d.SpecializationId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure Appointment-Patient relationship
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Pacienti)
                .WithMany()
                .HasForeignKey(a => a.PacientId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure Appointment-Doctor relationship
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Doctor)
                .WithMany()
                .HasForeignKey(a => a.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure Appointment-User relationship (who created the appointment)
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.CreatedByUser)
                .WithMany()
                .HasForeignKey(a => a.CreatedByUserId)
                .OnDelete(DeleteBehavior.SetNull); // If user is deleted, set to null but keep appointment

            // Ensure string properties are not nullable
            modelBuilder.Entity<Doctor>()
                .Property(d => d.Nume)
                .IsRequired();

            modelBuilder.Entity<Specialization>()
                .Property(s => s.Nume)
                .IsRequired();

            modelBuilder.Entity<Pacienti>()
                .Property(p => p.Nume)
                .IsRequired();

            modelBuilder.Entity<Pacienti>()
                .Property(p => p.Telefon)
                .IsRequired();

            modelBuilder.Entity<Appointment>()
                .Property(a => a.Status)
                .IsRequired();
        }
    }
}

