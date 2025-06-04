using Microsoft.Extensions.Logging;
using WildGrowth.Core.Mediator.Abstractions;
using WildGrowth.Domain.Events.Abstractions;
using WildGrowth.Extensions;
using WildGrowth.Infrastructure.Behaviors;

namespace WildGrowth.Infrastructure.Middlewares;

/// <summary>
///     Middleware for handling transactional outbox behavior.
/// </summary>
public class TransactionalOutboxMiddleware : IMiddleware
{
    private readonly ILogger<TransactionalOutboxMiddleware> _logger;
    private readonly IReadOnlyCollection<ITransactionalOutboxBehavior> _transactionalOutboxBehaviors;

    public TransactionalOutboxMiddleware(
        ILogger<TransactionalOutboxMiddleware> logger,
        IEnumerable<ITransactionalOutboxBehavior> transactionalOutboxBehaviors)
    {
        _logger = logger;
        _transactionalOutboxBehaviors = transactionalOutboxBehaviors.ToList();
    }

    /// <summary>
    ///     Test method to simulate a delay before processing the request.
    /// </summary>
    public void Before()
    {
        Console.WriteLine("Before Transactional Outbox Middleware");
    }

    /// <summary>
    ///     Test method to simulate a delay before processing the request.
    /// </summary>
    /// <param name="cancellationToken"></param>
    public async Task BeforeAsync(CancellationToken cancellationToken = default)
    {
        await Task.Delay(1000, cancellationToken);
        Console.WriteLine("BeforeAsync Transactional Outbox Middleware");
    }

    /// <summary>
    ///     Publishes <see cref="DomainEvent"/>s and saves changes after the request is completed.
    /// </summary>
    /// <param name="cancellationToken"></param>
    public async Task AfterAsync(CancellationToken cancellationToken = default)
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
            await behavior.SaveChangesAsync(cancellationToken);
        }

        _logger.DebugTransactionCompleted();
    }
}
