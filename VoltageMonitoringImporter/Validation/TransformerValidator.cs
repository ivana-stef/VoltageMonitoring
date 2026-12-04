using System.Globalization;
using System.Text.Json;
using VoltageMonitoringData.Entities;
using VoltageMonitoringImporter.Json;

namespace VoltageMonitoringImporter.Validation
{
    public static class TransformerValidator
    {
        public static ValidatedTransformer? Validate(TransformerJson? input, ImportReport report)
        {
            report.TransformersProcessed++;

            if (input == null)
            {
                report.AddIssue(ImportIssue.TransformerMissing);
                return null;
            }

            int readingCount = input.VoltageReadings?.Count ?? 0;
            report.ReadingsProcessed += readingCount;

            if (input.AssetId is not int assetId || assetId <= 0)
            {
                report.AddIssue(ImportIssue.AssetIdMissingOrInvalid);
                return null;
            }

            string? name = input.Name?.Trim();

            if (string.IsNullOrEmpty(name))
            {
                report.AddIssue(ImportIssue.NameMissing);
                return null;
            }

            if (!HealthStatusParser.TryParse(input.Health, out var healthStatus))
            {
                report.AddIssue(ImportIssue.HealthMissingOrInvalid);
                return null;
            }

            if (input.Health != healthStatus.ToString())
            {
                report.AddIssue(ImportIssue.HealthNormalized);
            }

            string? region = input.Region?.Trim();
            if (string.IsNullOrEmpty(region))
            {
                region = null;
                report.AddIssue(ImportIssue.RegionMissing);
            }

            var transformer = new Transformer { AssetId = assetId, Name = name, Region = region, Health = healthStatus };

            var readings = new List<VoltageReading>(readingCount);

            if (readingCount == 0)
            {
                report.AddIssue(ImportIssue.NoReadings);
            }
            else
            {
                foreach (VoltageReadingJson? readingInput in input.VoltageReadings!)
                {
                    VoltageReading? reading = ValidateReading(assetId, readingInput, report);
                    if (reading is not null)
                    {
                        readings.Add(reading);
                    }
                }
            }

            report.TransformersAccepted++;
            report.ReadingsAccepted += readings.Count;

            return new ValidatedTransformer(transformer, readings);

        }

        private static VoltageReading? ValidateReading(int assetId, VoltageReadingJson? input, ImportReport report)
        {
            if (input is null)
            {
                report.AddIssue(ImportIssue.ReadingMissing);
                return null;
            }

            if (!TimestampParser.TryParse(input.Timestamp, out DateTimeOffset timestamp))
            {
                report.AddIssue(ImportIssue.TimestampInvalid);
                return null;
            }

            if (!TryParseVoltage(input.Voltage, out float voltage))
            {
                report.AddIssue(ImportIssue.VoltageMissingOrInvalid);
                return null;
            }

            return new VoltageReading
            {
                AssetId = assetId,
                Timestamp = timestamp,
                Voltage = voltage
            };
        }

        private static bool TryParseVoltage(JsonElement element, out float voltage)
        {
            voltage = 0;

            bool parsed = element.ValueKind switch
            {
                JsonValueKind.String => float.TryParse(element.GetString(), NumberStyles.Float,
                                            CultureInfo.InvariantCulture, out voltage),
                JsonValueKind.Number => element.TryGetSingle(out voltage),
                _ => false
            };

            return parsed && float.IsFinite(voltage) && voltage > 0;
        }
    }
}
