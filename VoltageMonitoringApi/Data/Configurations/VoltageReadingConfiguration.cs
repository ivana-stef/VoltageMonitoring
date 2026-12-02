using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VoltageMonitoringApi.Data.Entities;

namespace VoltageMonitoringApi.Data.Configurations
{
    public class VoltageReadingConfiguration : IEntityTypeConfiguration<VoltageReading>
    {
        public void Configure(EntityTypeBuilder<VoltageReading> builder)
        {
            builder.ToTable("voltage_readings");

            builder.HasKey(r => new { r.AssetId, r.Timestamp });

            builder.Property(r => r.AssetId).HasColumnOrder(0);
            builder.Property(r => r.Voltage).HasColumnOrder(1);
            builder.Property(r => r.Timestamp).HasColumnOrder(2);

            builder.HasOne<Transformer>()
                .WithMany()
                .HasForeignKey(r => r.AssetId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
