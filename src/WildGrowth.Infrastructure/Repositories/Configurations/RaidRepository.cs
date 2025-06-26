using Microsoft.EntityFrameworkCore;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Core.Mapper;
using WildGrowth.Core.Mapper.Extensions;
using WildGrowth.Domain.Entities.Configurations;
using WildGrowth.Extensions;
using WildGrowth.Persistence;

namespace WildGrowth.Repositories.Configurations;

/// <summary>
///     Repository for the <see cref="Raid"/> entity.
/// </summary>
public class RaidRepository : IRaidRepository
{
    private readonly IMapperProvider _mapperProvider;
    private readonly DbSet<Raid> _raids;

    protected RaidRepository(IApplicationContext context, IMapperProvider mapperProvider)
    {
        _raids = context.Raids ?? throw new ArgumentNullException(nameof(context));
        _mapperProvider = mapperProvider ?? throw new ArgumentNullException(nameof(mapperProvider));
    }

    /// <inheritdoc />
    public virtual async Task<bool> ExistsAsync(string raidType, CancellationToken cancellationToken = default)
#pragma warning disable CA1828 // EfCore does not support AnyAsync with CosmosDb
        => await _raids
            .Where(x => x.Type == raidType)
            .CountAsync(cancellationToken) > 0;
#pragma warning restore CA1828

    /// <inheritdoc />
    public virtual Task<ConfigurationListResponse<RaidResponse>> ListAsync(CancellationToken cancellationToken = default)
        => _raids
            .AsNoTracking()
            .OrderBy(r => r.Order)
            .ProjectTo<RaidResponse>(_mapperProvider)
            .ToConfigurationListResponseAsync(cancellationToken);
}
