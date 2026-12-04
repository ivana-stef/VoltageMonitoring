using VoltageMonitoringImporter.Validation;

namespace VoltageMonitoringImporter.Tests.Validation
{
    public class TimestampParserTests
    {
        public static TheoryData<string, DateTimeOffset> ValidTimestamps => new()
        {
            { "2026-09-29T23:00:00Z",         Utc(2026, 9, 29, 23) },
            { "2026-09-29T23:00:00.000Z",     Utc(2026, 9, 29, 23) },
            { "2026-09-29T23:00:00.5Z",       Utc(2026, 9, 29, 23).AddMilliseconds(500) },
            { "2026-09-29T23:00:00+02:00",    Utc(2026, 9, 29, 21) },
            { "2026-09-29T23:00:00-05:00",    Utc(2026, 9, 30, 4) },
            { "2026-09-29T23:00:00",          Utc(2026, 9, 29, 23) },
            { " 2026-09-29T23:00:00Z ",       Utc(2026, 9, 29, 23) },
        };

        [Theory]
        [MemberData(nameof(ValidTimestamps))]
        public void TryParse_Iso8601_ReturnsUtcTimestamp(string input, DateTimeOffset expected)
        {
            bool result = TimestampParser.TryParse(input, out DateTimeOffset timestamp);

            Assert.True(result);
            Assert.Equal(expected, timestamp);
            Assert.Equal(TimeSpan.Zero, timestamp.Offset);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("not a date")]
        [InlineData("2026-13-01T00:00:00Z")]
        [InlineData("2026-02-30T00:00:00Z")]
        [InlineData("2026-09-29T25:00:00Z")]
        [InlineData("2026-09-29T23:00:00+15:00")]
        [InlineData("01/02/2026 10:00")]
        [InlineData("29.09.2026 23:00")]
        [InlineData("2026-09-29")]
        [InlineData("2026-09-29T23:00Z")]
        [InlineData("2026-09-29 23:00:00Z")]
        [InlineData("Sep 29 2026 11pm")]
        [InlineData("1727650800")]
        public void TryParse_InvalidValue_ReturnsFalse(string? input)
        {
            bool result = TimestampParser.TryParse(input, out _);

            Assert.False(result);
        }

        private static DateTimeOffset Utc(int year, int month, int day, int hour) =>
            new(year, month, day, hour, 0, 0, TimeSpan.Zero);
    }
}
