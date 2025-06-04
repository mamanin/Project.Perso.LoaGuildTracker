using WildGrowth.Domain.Events.Abstractions;

namespace WildGrowth.Infrastructure.Behaviors;

/// <summary>
///     Transactional outbox behavior interface for publishing all the <see cref="IDomainEvent" />.
/// </summary>
public interface ITransactionalOutboxBehavior : IDisposable
{
    /// <summary>
    ///     Publish the <see cref="IDomainEvent" /> registered in the unit of work scope.
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task PublishEventsAsync(CancellationToken cancellationToken = default);
    
    /// <summary>
    ///     Save changes to the database and publish.
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
