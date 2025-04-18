using WildGrowth.Domain.Entities.AppData;

namespace WildGrowth.Repositories.AppData;

/// <summary>
///     Interface for the <see cref="UserPreferences"/> entity.
/// </summary>
public interface IUserPreferencesRepository
{
    /// <summary>
    ///     Get a <see cref="UserPreferences"/> entity by the user id.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    Task<T?> GetAsync<T>(Guid id, CancellationToken cancellationToken);
    
    /// <summary>
    ///     Add a <see cref="UserPreferences"/> entities.
    /// </summary>
    /// <param name="userPreferences"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<UserPreferences> CreateAsync(UserPreferences userPreferences, CancellationToken cancellationToken = default);
}
