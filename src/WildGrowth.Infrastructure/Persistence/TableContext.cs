using Azure.Data.Tables;
using MediatR;
using Microsoft.Extensions.Logging;
using WildGrowth.Domain.Entities.Abstractions;
using WildGrowth.Domain.Events.Abstractions;
using WildGrowth.Extensions;
using WildGrowth.Infrastructure;

namespace WildGrowth.Persistence;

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

    /// <inheritdoc />
    public void RegisterEvents<T>(T entity) where T : DomainEntity, ITableEntity
    {
        if (!typeof(DomainEntity).IsAssignableFrom(typeof(T)))
            return;

        DomainEvents
            .AddRange(entity.DomainEvents);

        entity
            .DomainEvents
            .Clear();
    }

    /// <inheritdoc />
    public void RegisterEvents<T>(IEnumerable<T> entities) where T : DomainEntity, ITableEntity
    {
        entities
            .ToList()
            .ForEach(RegisterEvents);
    }

    /// <inheritdoc />
    public async Task PublishEventsAsync(CancellationToken cancellationToken = default)
    {
        foreach (var domainEvent in DomainEvents)
        {
            _logger.InfoPublishingDomainEvents(domainEvent.GetType().Name);
            await _publisher.Publish(domainEvent, cancellationToken);
        }
    }
}
