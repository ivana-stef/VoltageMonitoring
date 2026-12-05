using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using VoltageMonitoringApi.Common;
using VoltageMonitoringData;

namespace VoltageMonitoringApi.Features
{
    public enum BucketSize { Hour, Day }

    public sealed class GetReadingsQuery : IQuery<ReadingsResult>, IValidatableObject
    {
        public const int MaxTransformers = 10;

        [Required, MinLength(1), MaxLength(MaxTransformers)]
        public int[] AssetIds { get; init; } = [];

        [Required]
        public DateTimeOffset? From { get; init; }

        [Required]
        public DateTimeOffset? To { get; init; }

        public BucketSize Bucket { get; init; } = BucketSize.Hour;

        public static TimeSpan MaxRange(BucketSize bucket) => bucket switch
        {
            BucketSize.Hour => TimeSpan.FromDays(31),
            _ => TimeSpan.FromDays(2 * 365),
        };

        public static TimeSpan Interval(BucketSize bucket) => bucket switch
        {
            BucketSize.Hour => TimeSpan.FromHours(1),
            _ => TimeSpan.FromDays(1),
        };

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (From is null || To is null)
                yield break;

            if (From >= To)
            {
                yield return new ValidationResult("'from' must be before 'to'.", [nameof(From), nameof(To)]);
            }
            else if (To - From > MaxRange(Bucket))
            {
                yield return new ValidationResult(
                    $"With '{Bucket}' buckets the range can be at most {MaxRange(Bucket).TotalDays} days.",
                    [nameof(From), nameof(To)]);
            }
        }
    }

    public sealed record ReadingPoint(DateTimeOffset Time, double Avg, double Min, double Max);

    public sealed record ReadingSeries(int AssetId, string Name, IReadOnlyList<ReadingPoint> Points);

    public sealed record ReadingsResult(BucketSize Bucket, DateTimeOffset From, DateTimeOffset To, IReadOnlyList<ReadingSeries> Series);

    public sealed class GetReadingsHandler : IQueryHandler<GetReadingsQuery, ReadingsResult>
    {
        private readonly AppDbContext _dbContext;

        public GetReadingsHandler(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ReadingsResult> HandleAsync(GetReadingsQuery query, CancellationToken cancellationToken)
        {
            DateTimeOffset from = query.From!.Value.ToUniversalTime();
            DateTimeOffset to = query.To!.Value.ToUniversalTime();
            int[] assetIds = query.AssetIds.Distinct().ToArray();
            TimeSpan interval = GetReadingsQuery.Interval(query.Bucket);

            Dictionary<int, string> names = await _dbContext.Transformers
                .AsNoTracking()
                .Where(t => assetIds.Contains(t.AssetId))
                .ToDictionaryAsync(t => t.AssetId, t => t.Name, cancellationToken);

            List<BucketRow> rows = await _dbContext.Database.SqlQuery<BucketRow>($"""
                SELECT asset_id,
                       date_bin({interval}, timestamp, TIMESTAMPTZ '2000-01-01 00:00:00+00') AS bucket_start,
                       avg(voltage)::float8 AS avg_voltage,
                       min(voltage)::float8 AS min_voltage,
                       max(voltage)::float8 AS max_voltage
                FROM voltage_readings
                WHERE asset_id = ANY({assetIds})
                  AND timestamp >= {from}
                  AND timestamp < {to}
                GROUP BY 1, 2
                ORDER BY 1, 2
                """).ToListAsync(cancellationToken);

            ILookup<int, BucketRow> rowsByAsset = rows.ToLookup(r => r.AssetId);

            List<ReadingSeries> series = assetIds
                .Where(names.ContainsKey)
                .Select(id => new ReadingSeries(
                    id,
                    names[id],
                    rowsByAsset[id].Select(r => new ReadingPoint(r.BucketStart, r.AvgVoltage, r.MinVoltage, r.MaxVoltage)).ToList()))
                .ToList();

            return new ReadingsResult(query.Bucket, from, to, series);
        }

        private sealed record BucketRow(int AssetId, DateTimeOffset BucketStart, double AvgVoltage, double MinVoltage, double MaxVoltage);
    }
}
