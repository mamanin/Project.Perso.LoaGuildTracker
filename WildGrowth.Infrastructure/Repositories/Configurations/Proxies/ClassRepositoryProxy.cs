using Microsoft.Extensions.Caching.Hybrid;
using WildGrowth.Application.Application.Models.Responses;
using WildGrowth.Application.Contexts;

namespace WildGrowth.Infrastructure.Repositories.Configurations.Proxies;

public class ClassRepositoryProxy : ClassRepository
{
    private const string ClassesKey = "classes";

    private readonly HybridCache _hybridCache;

    public ClassRepositoryProxy(HybridCache hybridCache, IApplicationContext context)
        : base(context)
    {
        _hybridCache = hybridCache;
    }

    public override async Task<ConfigurationListResponse<ClassResponse>> GetAllAsync(CancellationToken cancellationToken = default)
        => await _hybridCache
            .GetOrCreateAsync(
                ClassesKey,
                async cancel => await base.GetAllAsync(cancel),
                cancellationToken: cancellationToken);
}
