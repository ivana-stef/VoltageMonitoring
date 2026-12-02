using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VoltageMonitoringApi.Data.Entities;

namespace VoltageMonitoringApi.Data.Configurations
{
    public class TransformerConfiguration : IEntityTypeConfiguration<Transformer>
    {
        public void Configure(EntityTypeBuilder<Transformer> builder)
        {
            builder.ToTable("transformers", t =>
                t.HasCheckConstraint("ck_transformers_health", "health BETWEEN 1 AND 5"));

            builder.HasKey(t => t.AssetId);

            builder.Property(t => t.AssetId).ValueGeneratedNever();

            builder.Property(t => t.Name).IsRequired().HasMaxLength(100);
            builder.Property(t => t.Region).HasMaxLength(100);
            builder.Property(t => t.Health).IsRequired();

            builder.HasIndex(t => t.Region);
            builder.HasIndex(t => t.Health);
            builder.HasIndex(t => t.Name);

        }
    }
}
