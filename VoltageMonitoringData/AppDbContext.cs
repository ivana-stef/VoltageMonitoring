using Microsoft.EntityFrameworkCore;
using VoltageMonitoringData.Entities;

namespace VoltageMonitoringData
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Transformer> Transformers => Set<Transformer>();
        public DbSet<VoltageReading> VoltageReadings => Set<VoltageReading>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }

    }
}