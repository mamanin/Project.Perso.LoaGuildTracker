using Microsoft.EntityFrameworkCore;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Domain.Entities.Configurations;
using WildGrowth.Extensions;
using WildGrowth.Persistence;

namespace WildGrowth.Repositories.Configurations;

/// <summary>
///     Repository for the <see cref="Raid"/> entity.
/// </summary>
public class RaidRepository : IRaidRepository
{
    private readonly DbSet<Raid> _raids;

    protected RaidRepository(IApplicationContext context)
    {
        _raids = context.Raids ?? throw new ArgumentNullException(nameof(context.Raids));
    }

    /// <inheritdoc />
    public virtual Task<ConfigurationListResponse<RaidResponse>> GetAllAsync(CancellationToken cancellationToken = default)
        => _raids
            .AsNoTracking()
            .OrderBy(r => r.Order)
            .ProjectTo<RaidResponse>()
            .ToConfigurationListResponseAsync(cancellationToken);
}
