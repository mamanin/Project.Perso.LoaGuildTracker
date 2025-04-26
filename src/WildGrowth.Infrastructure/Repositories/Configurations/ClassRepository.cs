using Microsoft.EntityFrameworkCore;
using WildGrowth.Application.Mappers;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Domain.Entities.Configurations;
using WildGrowth.Extensions;
using WildGrowth.Persistence;
using WildGrowth.Providers;

namespace WildGrowth.Repositories.Configurations;

/// <summary>
///     Repository for the <see cref="Class"/> entity.
/// </summary>
public class ClassRepository : IClassRepository
{
    private readonly DbSet<Class> _classes;
    private readonly IMapperProvider _mapperProvider;

    protected ClassRepository(IApplicationContext context, IMapperProvider mapperProvider)
    {
        _classes = context.Classes ?? throw new ArgumentNullException(nameof(context));
        _mapperProvider = mapperProvider ?? throw new ArgumentNullException(nameof(mapperProvider));
    }

    /// <inheritdoc />
    public virtual async Task<bool> ExistsAsync(string classType, CancellationToken cancellationToken = default)
#pragma warning disable CA1828 // EfCore does not support AnyAsync with CosmosDb
        => await _classes
            .Where(x => x.Type == classType)
            .CountAsync(cancellationToken) > 0;
#pragma warning restore CA1828

    /// <inheritdoc />
    public virtual Task<ConfigurationListResponse<ClassResponse>> GetAllAsync(CancellationToken cancellationToken = default)
        => _classes
            .AsNoTracking()
            .OrderBy(c => c.Type)
            .ProjectTo<ClassResponse>(_mapperProvider)
            .ToConfigurationListResponseAsync(cancellationToken);
}
