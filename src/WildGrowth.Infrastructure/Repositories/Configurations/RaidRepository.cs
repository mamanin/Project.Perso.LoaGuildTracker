using Microsoft.EntityFrameworkCore;
using WildGrowth.Application.Application.Models.Responses;
using WildGrowth.Application.Persistence;
using WildGrowth.Application.Repositories.Configurations;
using WildGrowth.Domain.Domain.Entities.Configurations;
using WildGrowth.Infrastructure.Extensions;

namespace WildGrowth.Infrastructure.Repositories.Configurations;

/// <summary>
///     Repository for the <see cref="Raid"/> entity.
/// </summary>
public class RaidRepository : IRaidRepository
{
    private readonly DbSet<Raid> _raids;

    protected RaidRepository(IApplicationContext context)
    {
        _raids = context.Raids;
    }

    /// <inheritdoc />
    public virtual Task<ConfigurationListResponse<RaidResponse>> GetAllAsync(CancellationToken cancellationToken = default)
        => _raids
            .AsNoTracking()
            .OrderBy(r => r.Order)
            .ProjectTo<RaidResponse>()
            .ToConfigurationListResponseAsync(cancellationToken);
}
