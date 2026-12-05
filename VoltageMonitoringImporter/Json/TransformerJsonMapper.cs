using System.Globalization;
using System.Text.Json;

namespace VoltageMonitoringImporter.Json
{
    public static class TransformerJsonMapper
    {
        public static TransformerJson? Map(JsonElement element)
        {
            if (element.ValueKind != JsonValueKind.Object)
            {
                return null;
            }

            var transformer = new TransformerJson();

            foreach (JsonProperty property in element.EnumerateObject())
            {
                switch (property.Name.ToLowerInvariant())
                {
                    case "assetid": transformer.AssetId = ReadInt(property.Value); break;
                    case "name": transformer.Name = ReadString(property.Value); break;
                    case "region": transformer.Region = ReadString(property.Value); break;
                    case "health": transformer.Health = ReadString(property.Value); break;
                    case "voltagereadings": transformer.VoltageReadings = ReadReadings(property.Value); break;
                }
            }

            return transformer;
        }

        private static List<VoltageReadingJson?>? ReadReadings(JsonElement element)
        {
            if (element.ValueKind != JsonValueKind.Array)
            {
                return null;
            }

            var readings = new List<VoltageReadingJson?>(element.GetArrayLength());

            foreach (JsonElement item in element.EnumerateArray())
            {
                readings.Add(MapReading(item));
            }

            return readings;
        }

        private static VoltageReadingJson? MapReading(JsonElement element)
        {
            if (element.ValueKind != JsonValueKind.Object)
            {
                return null;
            }

            var reading = new VoltageReadingJson();

            foreach (JsonProperty property in element.EnumerateObject())
            {
                switch (property.Name.ToLowerInvariant())
                {
                    case "timestamp": reading.Timestamp = ReadString(property.Value); break;
                    case "voltage": reading.Voltage = property.Value; break;
                }
            }

            return reading;
        }

        private static string? ReadString(JsonElement element) =>
            element.ValueKind == JsonValueKind.String ? element.GetString() : null;

        private static int? ReadInt(JsonElement element) => element.ValueKind switch
        {
            JsonValueKind.Number when element.TryGetInt32(out int value) => value,
            JsonValueKind.String when int.TryParse(element.GetString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int value) => value,
            _ => null,
        };
    }
}
