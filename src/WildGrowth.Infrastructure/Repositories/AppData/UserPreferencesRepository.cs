using Microsoft.EntityFrameworkCore;
using WildGrowth.Application.Mappers;
using WildGrowth.Domain.Entities.Abstractions.Types;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Extensions;
using WildGrowth.Persistence;
using WildGrowth.Providers;

namespace WildGrowth.Repositories.AppData;

/// <summary>
///     Repository for the <see cref="UserPreferences"/> entity.
/// </summary>
public class UserPreferencesRepository : IUserPreferencesRepository
{
    private readonly DbSet<UserPreferences> _userPreferences;
    private readonly IMapperProvider _mapperProvider;

    public UserPreferencesRepository(IApplicationContext context, IMapperProvider mapperProvider)
    {
        _userPreferences = context.UsersPreferences ?? throw new ArgumentNullException(nameof(context));
        _mapperProvider = mapperProvider ?? throw new ArgumentNullException(nameof(mapperProvider));
    }

    /// <inheritdoc />
    public async Task<T?> GetAsync<T>(Guid id, CancellationToken cancellationToken)
        => await _userPreferences
            .AsNoTracking()
            .Where(x => x.Id == $"{DocumentType.UserPreferencesDocument}|{id}")
            .ProjectTo<T>(_mapperProvider)
            .SingleOrDefaultAsync(cancellationToken);

    public async Task<UserPreferences> CreateAsync(UserPreferences userPreferences, CancellationToken cancellationToken = default)
    {
        var result = await _userPreferences
            .AddAsync(userPreferences, cancellationToken);

        return result.Entity;
    }
}
