using System.Text.Json;
using VoltageMonitoringData.Enums;
using VoltageMonitoringImporter.Json;
using VoltageMonitoringImporter.Validation;

namespace VoltageMonitoringImporter.Tests.Validation
{
    public class TransformerValidatorTests
    {
        private const string ValidReading = """{ "timestamp": "2025-01-01T10:00:00Z", "voltage": 33000.5 }""";

        private static (ValidatedTransformer? Result, ImportReport Report) Validate(string json)
        {
            using JsonDocument document = JsonDocument.Parse(json);
            var report = new ImportReport();
            ValidatedTransformer? result = TransformerValidator.Validate(TransformerJsonMapper.Map(document.RootElement), report);
            return (result, report);
        }

        private static string Transformer(string assetId = "1", string name = "\"T1\"", string region = "\"North\"",
            string health = "\"Good\"", string readings = $"[{ValidReading}]") =>
            $$"""{ "assetId": {{assetId}}, "name": {{name}}, "region": {{region}}, "health": {{health}}, "voltageReadings": {{readings}} }""";

        private static int IssueCount(ImportReport report, ImportIssue issue) =>
            report.IssuesFound.GetValueOrDefault(issue);

        [Fact]
        public void ValidTransformer_IsAccepted_WithoutIssues()
        {
            var (result, report) = Validate(Transformer());

            Assert.NotNull(result);
            Assert.Equal(1, result.Transformer.AssetId);
            Assert.Equal("T1", result.Transformer.Name);
            Assert.Equal("North", result.Transformer.Region);
            Assert.Equal(HealthStatus.Good, result.Transformer.Health);
            var reading = Assert.Single(result.Readings);
            Assert.Equal(33000.5f, reading.Voltage);
            Assert.Empty(report.IssuesFound);
        }

        [Fact]
        public void NullEntry_IsSkipped()
        {
            var (result, report) = Validate("null");

            Assert.Null(result);
            Assert.Equal(1, IssueCount(report, ImportIssue.TransformerMissing));
        }

        [Theory]
        [InlineData("null")]
        [InlineData("\"abc\"")]
        [InlineData("0")]
        [InlineData("-5")]
        [InlineData("1.5")]
        [InlineData("true")]
        public void AssetIdInvalid_IsSkipped(string assetId)
        {
            var (result, report) = Validate(Transformer(assetId: assetId));

            Assert.Null(result);
            Assert.Equal(1, IssueCount(report, ImportIssue.AssetIdMissingOrInvalid));
        }

        [Fact]
        public void AssetIdMissing_IsSkipped()
        {
            var (result, report) = Validate("""{ "name": "T1", "health": "Good" }""");

            Assert.Null(result);
            Assert.Equal(1, IssueCount(report, ImportIssue.AssetIdMissingOrInvalid));
        }

        [Fact]
        public void AssetIdAsNumericString_IsAccepted()
        {
            var (result, _) = Validate(Transformer(assetId: "\"42\""));

            Assert.NotNull(result);
            Assert.Equal(42, result.Transformer.AssetId);
        }

        [Theory]
        [InlineData("null")]
        [InlineData("\"\"")]
        [InlineData("\"   \"")]
        [InlineData("123")]
        public void NameMissingOrBlank_IsSkipped(string name)
        {
            var (result, report) = Validate(Transformer(name: name));

            Assert.Null(result);
            Assert.Equal(1, IssueCount(report, ImportIssue.NameMissing));
        }

        [Theory]
        [InlineData("\"GOOD\"")]
        public void HealthWrongCaseOrSpaces_IsAccepted_AndReported(string health)
        {
            var (result, report) = Validate(Transformer(health: health));

            Assert.NotNull(result);
            Assert.Equal(HealthStatus.Good, result.Transformer.Health);
            Assert.Equal(1, IssueCount(report, ImportIssue.HealthNormalized));
        }

        [Theory]
        [InlineData("null")]
        [InlineData("\"Unknown\"")]
        [InlineData("\"\"")]
        [InlineData("3")]
        public void HealthMissingOrInvalid_IsSkipped(string health)
        {
            var (result, report) = Validate(Transformer(health: health));

            Assert.Null(result);
            Assert.Equal(1, IssueCount(report, ImportIssue.HealthMissingOrInvalid));
        }

        [Theory]
        [InlineData("null")]
        [InlineData("\"\"")]
        [InlineData("\"  \"")]
        public void RegionMissing_IsAcceptedAsNull_AndReported(string region)
        {
            var (result, report) = Validate(Transformer(region: region));

            Assert.NotNull(result);
            Assert.Null(result.Transformer.Region);
            Assert.Equal(1, IssueCount(report, ImportIssue.RegionMissing));
        }

        [Theory]
        [InlineData("null")]
        [InlineData("[]")]
        public void ReadingsMissingOrEmpty_TransformerIsAccepted(string readings)
        {
            var (result, report) = Validate(Transformer(readings: readings));

            Assert.NotNull(result);
            Assert.Empty(result.Readings);
            Assert.Equal(1, IssueCount(report, ImportIssue.NoReadings));
        }

        [Theory]
        [InlineData("""{ "voltage": 33000 }""")]
        [InlineData("""{ "timestamp": null, "voltage": 33000 }""")]
        [InlineData("""{ "timestamp": "not a date", "voltage": 33000 }""")]
        [InlineData("""{ "timestamp": 1735725600, "voltage": 33000 }""")]
        public void TimestampMissingOrInvalid_ReadingIsSkipped(string badReading)
        {
            var (result, report) = Validate(Transformer(readings: $"[{ValidReading}, {badReading}]"));

            Assert.NotNull(result);
            Assert.Single(result.Readings);
            Assert.Equal(1, IssueCount(report, ImportIssue.TimestampInvalid));
        }

        [Theory]
        [InlineData("null")]
        [InlineData("\"\"")]
        [InlineData("\"abc\"")]
        [InlineData("-1")]
        [InlineData("true")]
        [InlineData("{}")]
        public void VoltageMissingOrInvalid_ReadingIsSkipped(string voltage)
        {
            string badReading = $$"""{ "timestamp": "2025-01-01T11:00:00Z", "voltage": {{voltage}} }""";

            var (result, report) = Validate(Transformer(readings: $"[{ValidReading}, {badReading}]"));

            Assert.NotNull(result);
            Assert.Single(result.Readings);
            Assert.Equal(1, IssueCount(report, ImportIssue.VoltageMissingOrInvalid));
        }

        [Fact]
        public void VoltageAsNumericString_IsAccepted()
        {
            string reading = """{ "timestamp": "2025-01-01T10:00:00Z", "voltage": "33000.5" }""";

            var (result, _) = Validate(Transformer(readings: $"[{reading}]"));

            Assert.NotNull(result);
            Assert.Equal(33000.5f, Assert.Single(result.Readings).Voltage);
        }

        [Fact]
        public void SameTimestampSameVoltage_OneReadingIsKept()
        {
            var (result, report) = Validate(Transformer(readings: $"[{ValidReading}, {ValidReading}]"));

            Assert.NotNull(result);
            Assert.Single(result.Readings);
            Assert.True(IssueCount(report, ImportIssue.DuplicatedReading) > 0);
        }

        [Fact]
        public void SameTimestampDifferentVoltage_AllOccurrencesAreSkipped()
        {
            string other = """{ "timestamp": "2025-01-01T10:00:00Z", "voltage": 34000 }""";
            string unrelated = """{ "timestamp": "2025-01-01T11:00:00Z", "voltage": 33000 }""";

            var (result, report) = Validate(Transformer(readings: $"[{ValidReading}, {other}, {unrelated}]"));

            Assert.NotNull(result);
            Assert.Equal(new DateTimeOffset(2025, 1, 1, 11, 0, 0, TimeSpan.Zero), Assert.Single(result.Readings).Timestamp);
            Assert.Equal(2, IssueCount(report, ImportIssue.ConflictingReading));
        }
    }
}
