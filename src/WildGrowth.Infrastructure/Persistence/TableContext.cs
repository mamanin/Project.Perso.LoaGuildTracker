using MediatR;
using Microsoft.Extensions.Logging;
using WildGrowth.Application.Persistence;
using WildGrowth.Domain.Domain.Entities.Abstractions;
using WildGrowth.Domain.Domain.Events.Abstractions;
using WildGrowth.Infrastructure.Infrastructure;

namespace WildGrowth.Infrastructure.Persistence;

/// <summary>
///     Implementation of <see cref="ITableContext"/> and <see cref="IUnitOfWorkTableBehavior"/> that provides a way to register and publish <see cref="DomainEvent"/>.
/// </summary>
public class TableContext : ITableContext, IUnitOfWorkTableBehavior
{
    private readonly ILogger<TableContext> _logger;
    private readonly IPublisher _publisher;

    /// <summary>
    ///     The list of <see cref="DomainEvent"/> that have been registered.
    /// </summary>
    private List<IDomainEvent> DomainEvents { get; } = [];

    public TableContext(ILogger<TableContext> logger, IPublisher publisher)
    {
        _logger = logger;
        _publisher = publisher;
    }

    /// <summary>
    ///     Registers the <see cref="DomainEvent"/> of the specified entity.
    /// </summary>
    /// <param name="entity"></param>
    /// <typeparam name="T"></typeparam>
    public void RegisterEvents<T>(T entity)
    {
        if (!typeof(DomainEntity).IsAssignableFrom(typeof(T)))
            return;

        DomainEvents.AddRange((entity as DomainEntity)!.DomainEvents);

        (entity as DomainEntity)!.DomainEvents.Clear();
    }

    /// <summary>
    ///     Publishes the registered <see cref="DomainEvent"/>.
    /// </summary>
    /// <param name="cancellationToken"></param>
    public async Task PublishEventsAsync(CancellationToken cancellationToken = default)
    {
        foreach (var domainEvent in DomainEvents)
        {
            // TODO: log event
            await _publisher.Publish(domainEvent, cancellationToken);
        }
    }
}
