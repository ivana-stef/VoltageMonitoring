using Microsoft.EntityFrameworkCore;
using VoltageMonitoringApi.Data.Entities;

namespace VoltageMonitoringApi.Data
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