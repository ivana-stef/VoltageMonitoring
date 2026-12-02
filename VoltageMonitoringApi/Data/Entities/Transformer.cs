using VoltageMonitoringApi.Data.Enums;

namespace VoltageMonitoringApi.Data.Entities
{
    public class Transformer
    {
        public int AssetId { get; set; }
        public string Name { get; set; } = null!;
        public string? Region { get; set; }
        public HealthStatus Health { get; set; }
    }
}
