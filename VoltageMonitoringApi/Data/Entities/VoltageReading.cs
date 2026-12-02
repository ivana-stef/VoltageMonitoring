namespace VoltageMonitoringApi.Data.Entities
{
    public class VoltageReading
    {
        public int AssetId { get; set; }
        public DateTimeOffset Timestamp { get; set; }
        public float Voltage { get; set; }
    }
}
