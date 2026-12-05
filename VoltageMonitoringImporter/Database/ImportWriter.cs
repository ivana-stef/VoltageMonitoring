using Microsoft.EntityFrameworkCore;
using Npgsql;
using NpgsqlTypes;
using VoltageMonitoringData;
using VoltageMonitoringImporter.Validation;

namespace VoltageMonitoringImporter.Database
{
    public class ImportWriter : IImportWriter
    {
        private readonly AppDbContext _db;

        public ImportWriter(AppDbContext db)
        {
            _db = db;
        }

        private NpgsqlConnection Connection => (NpgsqlConnection)_db.Database.GetDbConnection();

        public async Task PrepareAsync(CancellationToken cancellationToken)
        {
            await _db.Database.OpenConnectionAsync(cancellationToken);

            const string sql = """"
                CREATE TEMP TABLE IF NOT EXISTS staging_transformers (LIKE transformers) ON COMMIT DELETE ROWS;
                CREATE TEMP TABLE IF NOT EXISTS staging_voltage_readings (LIKE voltage_readings) ON COMMIT DELETE ROWS;
                """";

            await using var command = new NpgsqlCommand(sql, Connection);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }

        public async Task<WriteResult> WriteBatchAsync(IReadOnlyList<ValidatedTransformer> batch, CancellationToken cancellationToken)
        {
            if (batch.Count == 0)
            {
                return new WriteResult(0, 0);
            }

            await using NpgsqlTransaction transaction = await Connection.BeginTransactionAsync(cancellationToken);

            await CopyTransformersAsync(batch, cancellationToken);
            await CopyReadingsAsync(batch, cancellationToken);

            int transformers = await ExecuteAsync(UpsertTransformersSql, transaction, cancellationToken);
            int readings = await ExecuteAsync(InsertReadingsSql, transaction, cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return new WriteResult(transformers, readings);
        }

        private async Task CopyTransformersAsync(IReadOnlyList<ValidatedTransformer> batch, CancellationToken cancellationToken)
        {
            await using NpgsqlBinaryImporter importer = await Connection.BeginBinaryImportAsync(
                "COPY staging_transformers (asset_id, name, region, health) FROM STDIN (FORMAT BINARY)", cancellationToken);

            foreach (ValidatedTransformer item in batch)
            {
                await importer.StartRowAsync(cancellationToken);
                await importer.WriteAsync(item.Transformer.AssetId, NpgsqlDbType.Integer, cancellationToken);
                await importer.WriteAsync(item.Transformer.Name, NpgsqlDbType.Varchar, cancellationToken);

                if (item.Transformer.Region is null)
                    await importer.WriteNullAsync(cancellationToken);
                else
                    await importer.WriteAsync(item.Transformer.Region, NpgsqlDbType.Varchar, cancellationToken);

                await importer.WriteAsync((short)item.Transformer.Health, NpgsqlDbType.Smallint, cancellationToken);
            }

            await importer.CompleteAsync(cancellationToken);
        }

        private async Task CopyReadingsAsync(IReadOnlyList<ValidatedTransformer> batch, CancellationToken cancellationToken)
        {
            await using NpgsqlBinaryImporter importer = await Connection.BeginBinaryImportAsync(
                "COPY staging_voltage_readings (asset_id, voltage, timestamp) FROM STDIN (FORMAT BINARY)", cancellationToken);

            foreach (ValidatedTransformer item in batch)
            {
                foreach (var reading in item.Readings)
                {
                    await importer.StartRowAsync(cancellationToken);
                    await importer.WriteAsync(reading.AssetId, NpgsqlDbType.Integer, cancellationToken);
                    await importer.WriteAsync(reading.Voltage, NpgsqlDbType.Real, cancellationToken);
                    await importer.WriteAsync(reading.Timestamp, NpgsqlDbType.TimestampTz, cancellationToken);
                }
            }

            await importer.CompleteAsync(cancellationToken);
        }

        private const string UpsertTransformersSql = """
            INSERT INTO transformers (asset_id, name, region, health)
            SELECT asset_id, name, region, health FROM staging_transformers
            ON CONFLICT (asset_id) DO UPDATE
                SET name = EXCLUDED.name, region = EXCLUDED.region, health = EXCLUDED.health
                WHERE (transformers.name, transformers.region, transformers.health)
                      IS DISTINCT FROM (EXCLUDED.name, EXCLUDED.region, EXCLUDED.health);
            """;

        private const string InsertReadingsSql = """
            INSERT INTO voltage_readings (asset_id, voltage, timestamp)
            SELECT asset_id, voltage, timestamp FROM staging_voltage_readings
            ON CONFLICT (asset_id, timestamp) DO NOTHING;
            """;

        private async Task<int> ExecuteAsync(string sql, NpgsqlTransaction transaction, CancellationToken cancellationToken)
        {
            await using var command = new NpgsqlCommand(sql, Connection, transaction);
            return await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
}
