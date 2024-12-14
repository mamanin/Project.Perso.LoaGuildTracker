using Microsoft.EntityFrameworkCore;
using WildGrowth.Application.Application.Models.Responses;
using WildGrowth.Application.Contexts;
using WildGrowth.Application.Repositories.Configurations;
using WildGrowth.Domain.Entities.Configurations;
using WildGrowth.Infrastructure.Extensions;

namespace WildGrowth.Infrastructure.Repositories.Configurations;

public class ClassRepository : IClassRepository
{
    private readonly DbSet<Class> _classes;

    protected ClassRepository(IApplicationContext context)
    {
        _classes = context.Classes;
    }

    public virtual Task<ConfigurationListResponse<ClassResponse>> GetAllAsync(CancellationToken cancellationToken = default)
        => _classes
            .AsNoTracking()
            .OrderBy(c => c.Type)
            .ProjectTo<ClassResponse>()
            .ToConfigurationListResponseAsync(cancellationToken);
}
