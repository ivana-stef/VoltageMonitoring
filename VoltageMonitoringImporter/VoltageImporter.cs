using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Text.Json;
using VoltageMonitoringImporter.Json;

namespace VoltageMonitoringImporter
{
    public class VoltageImporter
    {
        private readonly ILogger<VoltageImporter> _logger;
        public VoltageImporter(ILogger<VoltageImporter> logger)
        {
            _logger = logger;
        }

        public async Task RunAsync(string filePath, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Starting voltage import process.");
            var stopwatch = Stopwatch.StartNew();

            var jsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web);

            int transformerCount = 0;
            int readingCount = 0;
            int nullEntries = 0;

            await using var stream = File.OpenRead(filePath);
            await foreach (var transformer in JsonSerializer.DeserializeAsyncEnumerable<TransformerJson>(stream, jsonOptions, cancellationToken))
            {
                if (transformer == null)
                {
                    nullEntries++;
                    _logger.LogWarning("Encountered a null transformer entry in the JSON file.");
                    continue;
                }

                else
                {
                    transformerCount++;
                    if (transformer.VoltageReadings != null)
                    {
                        readingCount += transformer.VoltageReadings.Count;
                    }
                }
            }

            stopwatch.Stop();
            _logger.LogInformation(
        "Read {Transformers} transformers and {Readings} readings in {ElapsedMs} ms ({NullEntries} null entries)",
        transformerCount, readingCount, stopwatch.ElapsedMilliseconds, nullEntries);

            return;
        }
    }
}
