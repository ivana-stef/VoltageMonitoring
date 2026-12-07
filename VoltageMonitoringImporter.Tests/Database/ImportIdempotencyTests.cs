using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Testcontainers.PostgreSql;
using VoltageMonitoringData;
using VoltageMonitoringImporter.Database;
using VoltageMonitoringImporter.Validation;

namespace VoltageMonitoringImporter.Tests.Database
{
    public class ImportIdempotencyTests : IAsyncLifetime
    {
        private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:17").Build();

        private const string Json = """
            [
              { "assetId": 1, "name": "T1", "region": "North", "health": "Good", "voltageReadings": [
                  { "timestamp": "2025-01-01T10:00:00Z", "voltage": 33000 },
                  { "timestamp": "2025-01-01T11:00:00Z", "voltage": 33100 },
                  { "timestamp": "2025-01-01T11:00:00Z", "voltage": 33100 }
              ] },
              { "assetId": 2, "name": "T2", "region": null, "health": "poor", "voltageReadings": [
                  { "timestamp": "2025-01-01T10:00:00Z", "voltage": 32000 },
                  { "timestamp": "2025-01-01T11:00:00Z", "voltage": "bad" }
              ] },
              { "assetId": 3, "name": "T3", "region": "South", "health": "Fair", "voltageReadings": [] },
              { "assetId": 1, "name": "Duplicate", "region": "East", "health": "Critical", "voltageReadings": [] }
            ]
            """;

        public async ValueTask InitializeAsync()
        {
            await _postgres.StartAsync(TestContext.Current.CancellationToken);

            await using AppDbContext db = CreateDbContext();
            await db.Database.MigrateAsync(TestContext.Current.CancellationToken);
        }

        public async ValueTask DisposeAsync() => await _postgres.DisposeAsync();

        private AppDbContext CreateDbContext() => new(
            new DbContextOptionsBuilder<AppDbContext>()
                .UseNpgsql(_postgres.GetConnectionString())
                .UseSnakeCaseNamingConvention()
                .Options);

        private async Task<ImportReport> Import()
        {
            await using AppDbContext db = CreateDbContext();
            var importer = new VoltageImporter(NullLogger<VoltageImporter>.Instance, new ImportWriter(db), maxReadingsPerBatch: 2);

            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(Json));
            return await importer.RunAsync(stream, TestContext.Current.CancellationToken);
        }

        private async Task<(int Transformers, int Readings)> CountRows()
        {
            await using AppDbContext db = CreateDbContext();
            CancellationToken ct = TestContext.Current.CancellationToken;
            return (await db.Transformers.CountAsync(ct), await db.VoltageReadings.CountAsync(ct));
        }

        [Fact]
        public async Task ImportTwice_SecondRunChangesNothing()
        {
            ImportReport first = await Import();
            var afterFirst = await CountRows();

            ImportReport second = await Import();
            var afterSecond = await CountRows();

            Assert.Equal((3, 3), afterFirst);
            Assert.Equal(afterFirst, afterSecond);

            Assert.Equal(3, first.TransformersWritten);
            Assert.Equal(3, first.ReadingsWritten);

            Assert.Equal(0, second.TransformersWritten);
            Assert.Equal(0, second.ReadingsWritten);
        }
    }
}
