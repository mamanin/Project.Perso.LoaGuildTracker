using Microsoft.EntityFrameworkCore;
using WildGrowth.Application.Contexts;
using WildGrowth.Application.Repositories.Configurations;
using WildGrowth.Application.Responses;
using WildGrowth.Domain.Entities.Configurations;
using WildGrowth.Infrastructure.Extensions;

namespace WildGrowth.Infrastructure.Repositories.Configurations;

public class RaidRepository : IRaidRepository
{
    private readonly DbSet<Raid> _raids;

    public RaidRepository(IApplicationContext context)
    {
        _raids = context.Raids;
    }

    public async Task<Raid> GetAsync(string type, CancellationToken cancellationToken = default)
    {
        await Task.Delay(1, cancellationToken);
        throw new NotImplementedException();
    }

    public virtual Task<ConfigurationListResponse<RaidResponse>> GetAllAsync(CancellationToken cancellationToken = default)
        => _raids
            .AsNoTracking()
            .ProjectTo<Raid, RaidResponse>()
            .OrderBy(x => x.Order)
            .ToConfigurationListResponseAsync(cancellationToken);
}