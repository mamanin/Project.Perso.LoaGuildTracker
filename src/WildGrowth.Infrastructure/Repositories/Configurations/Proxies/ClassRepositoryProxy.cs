using Microsoft.Extensions.Caching.Hybrid;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Core.Mapper;
using WildGrowth.Persistence;

namespace WildGrowth.Repositories.Configurations.Proxies;

/// <summary>
///     Proxy for the <see cref="ClassRepository"/> class.
/// </summary>
public class ClassRepositoryProxy : ClassRepository
{
    private const string ClassesKey = "/config/classes";
    private const string ClassExistsKey = "/config/classes/{0}/exists";

    private readonly HybridCache _hybridCache;

    public ClassRepositoryProxy(HybridCache hybridCache, IApplicationContext context, IMapperProvider mapperProvider)
        : base(context, mapperProvider)
    {
        _hybridCache = hybridCache ?? throw new ArgumentNullException(nameof(hybridCache));
    }

    /// <inheritdoc />
    public override async Task<bool> ExistsAsync(string classType, CancellationToken cancellationToken = default)
        => await _hybridCache.GetOrCreateAsync(
            string.Format(ClassExistsKey, classType),
            async cancel => await base.ExistsAsync(classType, cancel),
            cancellationToken: cancellationToken
        );

    /// <inheritdoc />
    public override async Task<ConfigurationListResponse<ClassResponse>> ListAsync(CancellationToken cancellationToken = default)
        => await _hybridCache.GetOrCreateAsync(
            ClassesKey,
            async cancel => await base.ListAsync(cancel),
            cancellationToken: cancellationToken
        );
}
