using VoltageMonitoringData.Enums;

namespace VoltageMonitoringImporter.Validation
{
    public static class HealthStatusParser
    {
        public static bool TryParse(string? rawValue, out HealthStatus status)
        {
            status = default;
            var trimmed = rawValue?.Trim();

            if (string.IsNullOrEmpty(trimmed))
                return false;

            if (!Enum.TryParse<HealthStatus>(trimmed, ignoreCase: true, out var parsed) || !Enum.IsDefined(parsed))
                return false;

            if (!string.Equals(parsed.ToString(), trimmed, StringComparison.OrdinalIgnoreCase))
                return false;

            status = parsed;
            return true;
        }
    }
}
