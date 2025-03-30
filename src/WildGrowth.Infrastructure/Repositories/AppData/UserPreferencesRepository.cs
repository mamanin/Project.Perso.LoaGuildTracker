using Microsoft.EntityFrameworkCore;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Persistence;

namespace WildGrowth.Repositories.AppData;

/// <summary>
///     Repository for the <see cref="UserPreferences"/> entity.
/// </summary>
public class UserPreferencesRepository : IUserPreferencesRepository
{
    private readonly DbSet<UserPreferences> _userPreferences;

    public UserPreferencesRepository(IApplicationContext context)
    {
        _userPreferences = context.UsersPreferences ?? throw new ArgumentNullException(nameof(context));
    }
    
    /// <inheritdoc />
    public async Task<UserPreferences> CreateAsync(UserPreferences userPreferences, CancellationToken cancellationToken = default)
    {
        var result = await _userPreferences
            .AddAsync(userPreferences, cancellationToken);

        return result.Entity;
    }
}
