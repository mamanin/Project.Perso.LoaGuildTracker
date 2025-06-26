using Microsoft.Extensions.Caching.Hybrid;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Core.Mapper;
using WildGrowth.Persistence;

namespace WildGrowth.Repositories.Configurations.Proxies;

/// <summary>
///     Proxy for the <see cref="RaidRepository"/> class.
/// </summary>
public class RaidRepositoryProxy : RaidRepository
{
    private const string RaidsKey = "/config/raids";
    private const string RaidExistsKey = "/config/raids/{0}/exists";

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
    public override async Task<ConfigurationListResponse<RaidResponse>> ListAsync(CancellationToken cancellationToken = default)
        => await _hybridCache.GetOrCreateAsync(
            RaidsKey,
            async cancel => await base.ListAsync(cancel),
            cancellationToken: cancellationToken
        );
}
