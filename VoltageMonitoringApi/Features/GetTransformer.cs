using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using VoltageMonitoringApi.Common;
using VoltageMonitoringData;
using VoltageMonitoringData.Entities;
using VoltageMonitoringData.Enums;

namespace VoltageMonitoringApi.Features
{
    public enum TransformerSortBy { Name, Region, Health, AssetId }

    public enum SortDirection { Asc, Desc }
    public class GetTransformersQuery : IQuery<PagedResult<TransformerDTO>>
    {
        public const int MaxPageSize = 100;

        [MaxLength(100)]
        public string? Search { get; init; }
        [MaxLength(100)]
        public string? Region { get; init; }

        public HealthStatus? Health { get; init; }

        public TransformerSortBy SortBy { get; init; } = TransformerSortBy.Name;

        public SortDirection SortDir { get; init; } = SortDirection.Asc;

        [Range(1, int.MaxValue)]
        public int Page { get; init; } = 1;

        [Range(1, MaxPageSize)]
        public int PageSize { get; init; } = 25;
    }

    public sealed record TransformerDTO(int AssetId, string Name, string? Region, HealthStatus Health);


    public sealed class GetTransformersHandler : IQueryHandler<GetTransformersQuery, PagedResult<TransformerDTO>>
    {
        private readonly AppDbContext _dbContext;
        public GetTransformersHandler(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<PagedResult<TransformerDTO>> HandleAsync(GetTransformersQuery query, CancellationToken cancellationToken)
        {
            IQueryable<Transformer> transformers = Filter(_dbContext.Transformers.AsNoTracking(), query);

            int totalCount = await transformers.CountAsync(cancellationToken);
            var items = await Sort(transformers, query.SortBy, query.SortDir)
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(t => new TransformerDTO(t.AssetId, t.Name, t.Region, t.Health))
            .ToListAsync(cancellationToken);
            return new PagedResult<TransformerDTO>(items, query.Page, query.PageSize, totalCount);
        }

        private static IQueryable<Transformer> Filter(IQueryable<Transformer> transformers, GetTransformersQuery query)
        {
            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                string pattern = $"%{EscapeLike(query.Search.Trim())}%";
                transformers = transformers.Where(t => EF.Functions.ILike(t.Name, pattern, @"\"));
            }

            if (!string.IsNullOrWhiteSpace(query.Region))
            {
                string region = query.Region.Trim();
                transformers = transformers.Where(t => t.Region == region);
            }

            if (query.Health is HealthStatus health)
            {
                transformers = transformers.Where(t => t.Health == health);
            }

            return transformers;
        }

        private static IQueryable<Transformer> Sort(IQueryable<Transformer> transformers, TransformerSortBy sortBy, SortDirection sortDir)
        {
            bool desc = sortDir == SortDirection.Desc;

            IOrderedQueryable<Transformer> ordered = sortBy switch
            {
                TransformerSortBy.Region => desc ? transformers.OrderByDescending(t => t.Region) : transformers.OrderBy(t => t.Region),
                TransformerSortBy.Health => desc ? transformers.OrderByDescending(t => t.Health) : transformers.OrderBy(t => t.Health),
                TransformerSortBy.AssetId => desc ? transformers.OrderByDescending(t => t.AssetId) : transformers.OrderBy(t => t.AssetId),
                _ => desc ? transformers.OrderByDescending(t => t.Name) : transformers.OrderBy(t => t.Name),
            };

            return ordered.ThenBy(t => t.AssetId);
        }
        private static string EscapeLike(string value) =>
           value.Replace(@"\", @"\\").Replace("%", @"\%").Replace("_", @"\_");

    }

}
