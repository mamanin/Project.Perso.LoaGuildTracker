using WildGrowth.Domain.Entities.AppData;

namespace WildGrowth.Repositories.AppData;

/// <summary>
///     Interface for the <see cref="User"/> entity repository.
/// </summary>
public interface IUserRepository
{
    /// <summary>
    ///     Retrieve a <see cref="User"/> entities by id.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<User?> GetEntityAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Get a <see cref="User"/> entity by its id.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    Task<T?> GetAsync<T>(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Create a <see cref="User"/> entity.
    /// </summary>
    /// <param name="user"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<User> CreateAsync(User user, CancellationToken cancellationToken = default);
}
