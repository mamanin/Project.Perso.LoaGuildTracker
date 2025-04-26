using Microsoft.Extensions.Caching.Hybrid;
using WildGrowth.Application.Mappers;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Persistence;
using WildGrowth.Providers;

namespace WildGrowth.Repositories.Configurations.Proxies;

/// <summary>
///     Proxy for the <see cref="ClassRepository"/> class.
/// </summary>
public class ClassRepositoryProxy : ClassRepository
{
    private const string ClassesKey = "classes";
    private const string ClassExistsKey = "class-exists-{0}";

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
    public override async Task<ConfigurationListResponse<ClassResponse>> GetAllAsync(CancellationToken cancellationToken = default)
        => await _hybridCache.GetOrCreateAsync(
            ClassesKey,
            async cancel => await base.GetAllAsync(cancel),
            cancellationToken: cancellationToken
        );
}
