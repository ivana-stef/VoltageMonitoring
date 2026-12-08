using Microsoft.EntityFrameworkCore;
using VoltageMonitoringApi.Common;
using VoltageMonitoringData;

namespace VoltageMonitoringApi.Features
{
    public sealed class GetRegionsQuery : IQuery<IReadOnlyList<string>>
    {
    }

    public sealed class GetRegionsHandler: IQueryHandler<GetRegionsQuery, IReadOnlyList<string>>
    {
        private readonly AppDbContext _dbContext;
        public GetRegionsHandler(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IReadOnlyList<string>> HandleAsync(GetRegionsQuery query, CancellationToken cancellationToken)
        {
            return await _dbContext.Transformers
                .AsNoTracking()
                .Where(t => t.Region != null)
                .Select(t => t.Region!)
                .Distinct()
                .OrderBy(r => r)
                .ToListAsync(cancellationToken);
        }
    }
}
