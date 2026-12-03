using System.Text.Json;

namespace VoltageMonitoringImporter.Json
{
    public class VoltageReadingJson
    {
        public string? Timestamp { get; set; }
        public JsonElement Voltage { get; set; }
    }
}
