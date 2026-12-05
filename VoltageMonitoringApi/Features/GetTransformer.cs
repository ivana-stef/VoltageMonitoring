using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using VoltageMonitoringApi.Common;
using VoltageMonitoringData;
using VoltageMonitoringData.Entities;
using VoltageMonitoringData.Enums;

namespace VoltageMonitoringApi.Features
{
    public class GetTransformer
    {
    }

    public class GetTransformersQuery : IQuery<PagedResult<TransformerDTO>>
    {
        public const int MaxPageSize = 100;

        [MaxLength(100)]
        public string? Search { get; init; }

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
            IQueryable<Transformer> transformers = _dbContext.Transformers.AsNoTracking();

            int totalCount = await transformers.CountAsync(cancellationToken);
            var items = await transformers
                .Select(t => new TransformerDTO(t.AssetId, t.Name, t.Region, t.Health))
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(t => new TransformerDTO(t.AssetId, t.Name, t.Region, t.Health))
            .ToListAsync(cancellationToken);
            return new PagedResult<TransformerDTO>(items, query.Page, query.PageSize, totalCount);
        }
    }

}
