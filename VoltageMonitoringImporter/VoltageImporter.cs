using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Text.Json;
using VoltageMonitoringData;
using VoltageMonitoringImporter.Json;
using VoltageMonitoringImporter.Validation;

namespace VoltageMonitoringImporter
{
    public class VoltageImporter
    {
        private static readonly JsonSerializerOptions jsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        private readonly ILogger<VoltageImporter> _logger;
        private readonly AppDbContext _db;
        public VoltageImporter(ILogger<VoltageImporter> logger, AppDbContext db)
        {
            _logger = logger;
            _db = db;
        }

        public async Task RunAsync(string filePath, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Starting import from {FilePath}.", filePath);
            var stopwatch = Stopwatch.StartNew();

            await using var stream = File.OpenRead(filePath);
            var report = new ImportReport();
            var importedTransformersAssetIds = new HashSet<int>();
            await foreach (var transformer in JsonSerializer.DeserializeAsyncEnumerable<TransformerJson>(stream, jsonOptions, cancellationToken))
            {
                ValidatedTransformer? validatedTransformer = TransformerValidator.Validate(transformer, report);
                if (validatedTransformer is  null)
                {
                    continue;
                }
                if (!importedTransformersAssetIds.Add(validatedTransformer.Transformer.AssetId))
                {
                    report.AddIssue(ImportIssue.DuplicatedTransformer);
                    continue;
                }
                report.TransformersAccepted++;
                report.ReadingsAccepted += validatedTransformer.Readings.Count;
            }

            stopwatch.Stop();
            LogReport(report, stopwatch.Elapsed);

            return;
        }

        private void LogReport(ImportReport report, TimeSpan elapsed)
        {
            _logger.LogInformation(
                "Import finished in {ElapsedMs} ms. Transformers: {TransformersAccepted} of {TransformersProcessed} accepted. Readings: {ReadingsAccepted} of {ReadingsProcessed} accepted.",
                (long)elapsed.TotalMilliseconds,
                report.TransformersAccepted, report.TransformersProcessed,
                report.ReadingsAccepted, report.ReadingsProcessed);

            if (report.IssuesFound.Count == 0)
            {
                _logger.LogInformation("No data problems found.");
                return;
            }

            foreach ((ImportIssue issue, int count) in report.IssuesFound.OrderBy(i => i.Key))
            {
                _logger.LogWarning("Data problem {Issue}: {Count}", issue, count);
            }
        }
    }
}
