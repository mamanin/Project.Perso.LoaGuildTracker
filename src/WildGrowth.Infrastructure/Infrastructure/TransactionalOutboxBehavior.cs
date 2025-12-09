using Microsoft.Extensions.Logging;
using WildGrowth.Core.Mediator;
using WildGrowth.Core.Mediator.Behaviors.Abstractions;
using WildGrowth.Domain.Events.Abstractions;
using WildGrowth.Extensions;

namespace WildGrowth.Infrastructure;

/// <summary>
///     Transactional outbox behavior interface for publishing all the <see cref="IDomainEvent"/>.
/// </summary>
public interface ITransactionalOutboxHandler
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

        var behaviors = transactionalOutboxBehaviors.ToList();
        if (behaviors.Count is 0)
            throw new ArgumentNullException(nameof(transactionalOutboxBehaviors));
        _transactionalOutboxBehaviors = behaviors.ToList();
    }

    /// <inheritdoc />
    protected override async ValueTask AfterAsync(TCommand request, TResult result, CancellationToken cancellationToken = default)
    {
        _logger.InfoTransactionalOutboxStarting(DateTime.Now, request.GetType().Name);

        foreach (var behavior in _transactionalOutboxBehaviors)
        {
            await behavior.PublishEventsAsync(cancellationToken);
        }

        foreach (var behavior in _transactionalOutboxBehaviors)
        {
            await behavior.SaveDirectChangesAsync(cancellationToken);
        }
    }
}
