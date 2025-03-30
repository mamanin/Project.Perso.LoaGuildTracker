using WildGrowth.Domain.Entities.AppData;

namespace WildGrowth.Repositories.AppData;

/// <summary>
///     Interface for the <see cref="Guild"/> entity.
/// </summary>
public interface IGuildRepository
{
    /// <summary>
    ///     Retrieve a <see cref="Guild"/> entities by id.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<Guild?> GetEntityAsync(Guid id, CancellationToken cancellationToken = default);
    
    /// <summary>
    ///     Get a <see cref="Guild"/> entity by its id.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    Task<T?> GetAsync<T>(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Add a <see cref="Guild"/> entities.
    /// </summary>
    /// <param name="guild"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<Guild> CreateAsync(Guild guild, CancellationToken cancellationToken = default);
}
