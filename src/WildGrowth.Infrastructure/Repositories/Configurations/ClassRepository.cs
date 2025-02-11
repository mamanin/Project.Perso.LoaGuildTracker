using Microsoft.EntityFrameworkCore;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Domain.Entities.Configurations;
using WildGrowth.Extensions;
using WildGrowth.Persistence;

namespace WildGrowth.Repositories.Configurations;

/// <summary>
///     Repository for the <see cref="Class"/> entity.
/// </summary>
public class ClassRepository : IClassRepository
{
    private readonly DbSet<Class> _classes;

    protected ClassRepository(IApplicationContext context)
    {
        _classes = context.Classes ?? throw new ArgumentNullException(nameof(context.Classes));
    }

    /// <inheritdoc />
    public virtual Task<ConfigurationListResponse<ClassResponse>> GetAllAsync(CancellationToken cancellationToken = default)
        => _classes
            .AsNoTracking()
            .OrderBy(c => c.Type)
            .ProjectTo<ClassResponse>()
            .ToConfigurationListResponseAsync(cancellationToken);
}
