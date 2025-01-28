using Microsoft.Extensions.Caching.Hybrid;
using WildGrowth.Application.Application.Models.Responses;
using WildGrowth.Application.Persistence;

namespace WildGrowth.Infrastructure.Repositories.Configurations.Proxies;

/// <summary>
///     Proxy for the <see cref="RaidRepository"/> class.
/// </summary>
public class RaidRepositoryProxy : RaidRepository
{
    private const string RaidsKey = "raids";

    private readonly HybridCache _hybridCache;

    public RaidRepositoryProxy(HybridCache hybridCache, IApplicationContext context)
        : base(context)
    {
        _hybridCache = hybridCache;
    }

    /// <inheritdoc />
    public override async Task<ConfigurationListResponse<RaidResponse>> GetAllAsync(CancellationToken cancellationToken = default)
        => await _hybridCache
            .GetOrCreateAsync(
                RaidsKey,
                async cancel => await base.GetAllAsync(cancel),
                cancellationToken: cancellationToken);
}
