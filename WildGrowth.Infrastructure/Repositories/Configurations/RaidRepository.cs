using Microsoft.EntityFrameworkCore;
using WildGrowth.Application.Application.Models.Responses;
using WildGrowth.Application.Contexts;
using WildGrowth.Application.Repositories.Configurations;
using WildGrowth.Domain.Entities.Configurations;
using WildGrowth.Infrastructure.Extensions;

namespace WildGrowth.Infrastructure.Repositories.Configurations;

public class RaidRepository : IRaidRepository
{
    private readonly DbSet<Raid> _raids;

    protected RaidRepository(IApplicationContext context)
    {
        _raids = context.Raids;
    }

    public virtual Task<ConfigurationListResponse<RaidResponse>> GetAllAsync(CancellationToken cancellationToken = default)
        => _raids
            .AsNoTracking()
            .OrderBy(r => r.Order)
            .ProjectTo<RaidResponse>()
            .ToConfigurationListResponseAsync(cancellationToken);
}
