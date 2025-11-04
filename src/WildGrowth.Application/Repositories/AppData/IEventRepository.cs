using WildGrowth.Domain.Entities.AppData;

namespace WildGrowth.Repositories.AppData;

/// <summary>
///     Interface for the <see cref="Event"/> entity repository.
/// </summary>
public interface IEventRepository
{
    /// <summary>
    ///     List all <see cref="Event"/> where the <see cref="Event.EventId"/> is contains in the given list.
    /// </summary>
    /// <param name="ids"></param>
    /// <param name="cancellationToken"></param>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    Task<T[]> ListAsync<T>(IEnumerable<Guid> ids, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Create a <see cref="Event"/> entity.
    /// </summary>
    /// <param name="event"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<Event> CreateAsync(Event @event, CancellationToken cancellationToken = default);
}
