using Microsoft.Extensions.Logging;
using WildGrowth.Core.Mediator;
using WildGrowth.Core.Mediator.Behaviors.Abstractions;
using WildGrowth.Domain.Events.Abstractions;
using WildGrowth.Extensions;

namespace WildGrowth.Infrastructure;

/// <summary>
///     Transactional outbox behavior interface for publishing all the <see cref="IDomainEvent"/>.
/// </summary>
public interface ITransactionalOutboxHandler : IDisposable
{
    /// <summary>
    ///     Publish the <see cref="IDomainEvent"/> registered in the unit of work scope.
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task PublishEventsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    ///     Save changes to the database and publish.
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task SaveDirectChangesAsync(CancellationToken cancellationToken = default);
}

/// <summary>
///     Middleware for handling transactional outbox behavior.
/// </summary>
public class TransactionalOutboxBehavior<TCommand, TResult> : PipelineBehavior<TCommand, TResult>
    where TCommand : ICommand<TResult>
{
    private readonly ILogger<TransactionalOutboxBehavior<TCommand, TResult>> _logger;
    private readonly IReadOnlyCollection<ITransactionalOutboxHandler> _transactionalOutboxBehaviors;

    public TransactionalOutboxBehavior(
        ILogger<TransactionalOutboxBehavior<TCommand, TResult>> logger,
        IEnumerable<ITransactionalOutboxHandler> transactionalOutboxBehaviors)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _transactionalOutboxBehaviors = transactionalOutboxBehaviors.ToList() ?? throw new ArgumentNullException(nameof(transactionalOutboxBehaviors));
    }

    /// <summary>
    ///     Publishes <see cref="DomainEvent"/>s and saves changes after the request is completed.
    /// </summary>
    /// <param name="request"></param>
    /// <param name="result"></param>
    /// <param name="cancellationToken"></param>
    protected override async ValueTask AfterAsync(TCommand request, TResult result, CancellationToken cancellationToken = default)
    {
        _logger.DebugStartingTransaction();

        _logger.DebugPublishingDomainEvents();

        foreach (var behavior in _transactionalOutboxBehaviors)
        {
            await behavior.PublishEventsAsync(cancellationToken);
        }

        _logger.DebugSavingChanges();

        foreach (var behavior in _transactionalOutboxBehaviors)
        {
            await behavior.SaveDirectChangesAsync(cancellationToken);
        }

        _logger.DebugTransactionCompleted();
    }
}
