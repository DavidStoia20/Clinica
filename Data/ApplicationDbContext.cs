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
