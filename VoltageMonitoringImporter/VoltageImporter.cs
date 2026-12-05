using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Text.Json;
using VoltageMonitoringImporter.Database;
using VoltageMonitoringImporter.Json;
using VoltageMonitoringImporter.Validation;

namespace VoltageMonitoringImporter
{
    public class VoltageImporter
    {
        private static readonly JsonSerializerOptions jsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        private readonly ILogger<VoltageImporter> _logger;
        private readonly IImportWriter _importWriter;
        private readonly int _maxReadingsPerBatch;
        public const int DefaultMaxReadingsPerBatch = 50_000;

        public VoltageImporter(ILogger<VoltageImporter> logger, IImportWriter importWriter, int maxReadingsPerBatch = DefaultMaxReadingsPerBatch)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxReadingsPerBatch);

            _logger = logger;
            _importWriter = importWriter;
            _maxReadingsPerBatch = maxReadingsPerBatch;
        }

        public async Task<ImportReport> RunAsync(string filePath, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Starting import from {FilePath}.", filePath);
            await using var stream = File.OpenRead(filePath);
            return await RunAsync(stream, cancellationToken);
        }

        public async Task<ImportReport> RunAsync(Stream stream, CancellationToken cancellationToken)
        {
            var stopwatch = Stopwatch.StartNew();
            var report = new ImportReport();
            var importedTransformersAssetIds = new HashSet<int>();
            var batch = new List<ValidatedTransformer>();
            int batchReadings = 0;

            await _importWriter.PrepareAsync(cancellationToken);

            await foreach (JsonElement element in JsonSerializer.DeserializeAsyncEnumerable<JsonElement>(stream, jsonOptions, cancellationToken))
            {
                TransformerJson? transformer = TransformerJsonMapper.Map(element);
                ValidatedTransformer? validatedTransformer = TransformerValidator.Validate(transformer, report);
                if (validatedTransformer is null)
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

                batch.Add(validatedTransformer);
                batchReadings += validatedTransformer.Readings.Count;

                if (batchReadings >= _maxReadingsPerBatch)
                {
                    await WriteBatchAsync(batch, report, cancellationToken);
                    batchReadings = 0;
                }
            }

            await WriteBatchAsync(batch, report, cancellationToken);

            stopwatch.Stop();
            LogReport(report, stopwatch.Elapsed);

            return report;
        }

        private async Task WriteBatchAsync(List<ValidatedTransformer> batch, ImportReport report, CancellationToken cancellationToken)
        {
            if (batch.Count == 0)
            {
                return;
            }

            WriteResult result = await _importWriter.WriteBatchAsync(batch, cancellationToken);
            report.BatchesWritten++;
            report.TransformersWritten += result.TransformersInsertedOrUpdated;
            report.ReadingsWritten += result.ReadingsInserted;

            _logger.LogDebug("Batch {Batch} written: {Transformers} transformers, {Readings} readings.",
                report.BatchesWritten, batch.Count, batch.Sum(t => t.Readings.Count));

            batch.Clear();
        }

        private void LogReport(ImportReport report, TimeSpan elapsed)
        {
            _logger.LogInformation(
                "Import finished in {ElapsedMs} ms. Transformers: {TransformersAccepted} of {TransformersProcessed} accepted. Readings: {ReadingsAccepted} of {ReadingsProcessed} accepted.",
                (long)elapsed.TotalMilliseconds,
                report.TransformersAccepted, report.TransformersProcessed,
                report.ReadingsAccepted, report.ReadingsProcessed);

            _logger.LogInformation(
                "Database ({Batches} batches): {Transformers} transformers inserted or changed, {Readings} new readings inserted.",
                report.BatchesWritten, report.TransformersWritten, report.ReadingsWritten);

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
