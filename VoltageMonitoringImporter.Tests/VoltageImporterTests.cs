using System.Text;
using Microsoft.Extensions.Logging.Abstractions;
using VoltageMonitoringImporter.Database;
using VoltageMonitoringImporter.Validation;

namespace VoltageMonitoringImporter.Tests
{
    public class VoltageImporterTests
    {
        private class FakeImportWriter : IImportWriter
        {
            public List<List<ValidatedTransformer>> Batches { get; } = [];

            public IEnumerable<ValidatedTransformer> Written => Batches.SelectMany(b => b);

            public Task PrepareAsync(CancellationToken cancellationToken) => Task.CompletedTask;

            public Task<WriteResult> WriteBatchAsync(IReadOnlyList<ValidatedTransformer> batch, CancellationToken cancellationToken)
            {
                Batches.Add(batch.ToList());
                return Task.FromResult(new WriteResult(batch.Count, batch.Sum(t => t.Readings.Count)));
            }
        }

        private static async Task<(ImportReport Report, FakeImportWriter Writer)> Import(string json)
        {
            var writer = new FakeImportWriter();
            var importer = new VoltageImporter(NullLogger<VoltageImporter>.Instance, writer);

            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(json));
            ImportReport report = await importer.RunAsync(stream, TestContext.Current.CancellationToken);

            return (report, writer);
        }

        [Fact]
        public async Task DuplicateAssetId_FirstIsAccepted_LaterAreSkippedAndReported()
        {
            string json = """
                [
                  { "assetId": 1, "name": "First", "region": "North", "health": "Good", "voltageReadings": [] },
                  { "assetId": 2, "name": "Other", "region": "North", "health": "Good", "voltageReadings": [] },
                  { "assetId": 1, "name": "Second", "region": "South", "health": "Poor", "voltageReadings": [] },
                  { "assetId": 1, "name": "Third", "region": "East", "health": "Fair", "voltageReadings": [] }
                ]
                """;

            var (report, writer) = await Import(json);

            Assert.Equal(4, report.TransformersProcessed);
            Assert.Equal(2, report.TransformersAccepted);
            Assert.Equal(2, report.IssuesFound[ImportIssue.DuplicatedTransformer]);
            Assert.Equal(["First", "Other"], writer.Written.Select(t => t.Transformer.Name));
        }

        [Fact]
        public async Task DuplicateAssetId_InvalidFirstEntry_DoesNotBlockLaterValidOne()
        {
            string json = """
                [
                  { "assetId": 1, "name": "", "region": "North", "health": "Good", "voltageReadings": [] },
                  { "assetId": 1, "name": "Valid", "region": "North", "health": "Good", "voltageReadings": [] }
                ]
                """;

            var (report, writer) = await Import(json);

            Assert.Equal(1, report.TransformersAccepted);
            Assert.False(report.IssuesFound.ContainsKey(ImportIssue.DuplicatedTransformer));
            Assert.Equal("Valid", Assert.Single(writer.Written).Transformer.Name);
        }
    }
}
