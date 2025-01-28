using Microsoft.EntityFrameworkCore;
using WildGrowth.Application.Application.Models.Responses;
using WildGrowth.Application.Persistence;
using WildGrowth.Application.Repositories.Configurations;
using WildGrowth.Domain.Domain.Entities.Configurations;
using WildGrowth.Infrastructure.Extensions;

namespace WildGrowth.Infrastructure.Repositories.Configurations;

/// <summary>
///     Repository for the <see cref="Class"/> entity.
/// </summary>
public class ClassRepository : IClassRepository
{
    private readonly DbSet<Class> _classes;

    protected ClassRepository(IApplicationContext context)
    {
        _classes = context.Classes;
    }

    /// <inheritdoc />
    public virtual Task<ConfigurationListResponse<ClassResponse>> GetAllAsync(CancellationToken cancellationToken = default)
        => _classes
            .AsNoTracking()
            .OrderBy(c => c.Type)
            .ProjectTo<ClassResponse>()
            .ToConfigurationListResponseAsync(cancellationToken);
}
