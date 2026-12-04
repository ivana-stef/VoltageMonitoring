using VoltageMonitoringData.Enums;
using VoltageMonitoringImporter.Validation;

namespace VoltageMonitoringImporter.Tests.Validation
{
    public class HealthStatusParserTests
    {
        [Theory]
        [InlineData("Excellent", HealthStatus.Excellent)]
        [InlineData("Good", HealthStatus.Good)]
        [InlineData("Fair", HealthStatus.Fair)]
        [InlineData("Poor", HealthStatus.Poor)]
        [InlineData("Critical", HealthStatus.Critical)]
        [InlineData("poor", HealthStatus.Poor)]
        [InlineData("GOOD", HealthStatus.Good)]
        [InlineData(" Excellent ", HealthStatus.Excellent)]
        [InlineData("\tCritical\n", HealthStatus.Critical)]
        public void TryParse_KnownName_ReturnsStatus(string input, HealthStatus expected)
        {
            bool result = HealthStatusParser.TryParse(input, out HealthStatus status);

            Assert.True(result);
            Assert.Equal(expected, status);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("Unknown")]
        [InlineData("Goo d")]
        [InlineData("1")]
        [InlineData("99")]
        [InlineData("-1")]
        [InlineData("0")]
        [InlineData("Good,Fair")]
        public void TryParse_InvalidValue_ReturnsFalse(string? input)
        {
            bool result = HealthStatusParser.TryParse(input, out _);

            Assert.False(result);
        }
    }
}
