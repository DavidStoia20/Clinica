using Clinica.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore; // Ensure this is included
using Microsoft.EntityFrameworkCore; // Add this line

namespace Clinica.Data
{
    /// <summary>
    /// The Entity Framework database context for the Clinica application.
    /// </summary>
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Pacienti> Pacienti { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Specialization> Specializations { get; set; }
        public DbSet<Appointment> Appointments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Example: Configure table names or relationships if needed
            // modelBuilder.Entity<Pacienti>().ToTable("Pacienti");
            // modelBuilder.Entity<Doctor>()
            //     .HasOne(d => d.Specialization)
            //     .WithMany()
            //     .HasForeignKey(d => d.SpecializationId)
            //     .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
