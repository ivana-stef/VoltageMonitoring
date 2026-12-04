using System.Globalization;

namespace VoltageMonitoringImporter.Validation
{
    public static class TimestampParser
    {
        private const string Iso8601Format = "yyyy-MM-dd'T'HH:mm:ss.FFFFFFFK";

        public static bool TryParse(string? text, out DateTimeOffset timestamp)
        {
            if (DateTimeOffset.TryParseExact(text?.Trim(), Iso8601Format, CultureInfo.InvariantCulture,
                    DateTimeStyles.AssumeUniversal, out DateTimeOffset parsed))
            {
                timestamp = parsed.ToUniversalTime();
                return true;
            }

            timestamp = default;
            return false;
        }
    }
}