using Microsoft.Extensions.Caching.Hybrid;
using WildGrowth.Application.Mappers;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Persistence;
using WildGrowth.Providers;

namespace WildGrowth.Repositories.Configurations.Proxies;

/// <summary>
///     Proxy for the <see cref="RaidRepository"/> class.
/// </summary>
public class RaidRepositoryProxy : RaidRepository
{
    private const string RaidsKey = "raids";
    private const string RaidExistsKey = "raid-exists-{0}";

    private readonly HybridCache _hybridCache;

    public RaidRepositoryProxy(HybridCache hybridCache, IApplicationContext context, IMapperProvider mapperProvider)
        : base(context, mapperProvider)
    {
        _hybridCache = hybridCache ?? throw new ArgumentNullException(nameof(hybridCache));
    }

    /// <inheritdoc />
    public override async Task<bool> ExistsAsync(string raidType, CancellationToken cancellationToken = default)
        => await _hybridCache.GetOrCreateAsync(
            string.Format(RaidExistsKey, raidType),
            async cancel => await base.ExistsAsync(raidType, cancel),
            cancellationToken: cancellationToken
        );

    /// <inheritdoc />
    public override async Task<ConfigurationListResponse<RaidResponse>> GetAllAsync(CancellationToken cancellationToken = default)
        => await _hybridCache.GetOrCreateAsync(
            RaidsKey,
            async cancel => await base.GetAllAsync(cancel),
            cancellationToken: cancellationToken
        );
}
