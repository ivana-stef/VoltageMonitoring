namespace VoltageMonitoringImporter.Json
{
    public class TransformerJson
    {
        public int? AssetId { get; set; }
        public string? Name { get; set; }
        public string? Region { get; set; }
        public string? Health { get; set; }
        public List<VoltageReadingJson?>? VoltageReadings { get; set; }
    }
}
