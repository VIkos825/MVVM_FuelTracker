using Microsoft.EntityFrameworkCore;
using MVVM_FuelTracker.Models;

namespace MVVM_FuelTracker.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public AppDbContext() { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Server=(localdb)\\mssqllocaldb;Database=FuelTrackerDb;" +
                    "Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        public DbSet<RefuelRecord> RefuelRecords { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<RefuelRecord>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Date).HasColumnName("RefuelDate");
                entity.Property(e => e.Liters).IsRequired();
                entity.Property(e => e.PricePerLiter).IsRequired();
                entity.Property(e => e.Mileage).IsRequired();
            });
        }
    }
}
