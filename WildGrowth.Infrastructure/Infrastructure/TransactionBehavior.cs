using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;
using WildGrowth.Application.Services;
using WildGrowth.Infrastructure.Extensions;
using WildGrowth.Infrastructure.Infrastructure.Core;

namespace WildGrowth.Infrastructure.Infrastructure;

/// <summary>
///     Manage all operations for working in a transactional context.
/// </summary>
public interface ITransactionHandler
{
    bool HasActiveTransaction { get; }

    /// <summary>
    ///     Starts a new transaction with the default isolation level
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken);

    /// <summary>
    ///     Commits all changes made to the database in the current transaction asynchronously.
    /// </summary>
    /// <param name="transaction"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task CommitTransactionAsync(IDbContextTransaction transaction, CancellationToken cancellationToken);

    /// <summary>
    ///     Create an <see cref="IExecutionStrategy" /> depending of the database connection configuration
    /// </summary>
    /// <returns></returns>
    IExecutionStrategy CreateExecutionStrategy();

    /// <summary>
    ///     Rollback all changes made to the database in the current transaction asynchronously.
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task RollbackTransactionAsync(CancellationToken cancellationToken);

    /// <summary>
    ///     Retuns the current transaction identifier
    /// </summary>
    /// <returns></returns>
    Guid GetTransactionIdentifier();
}

/// <summary>
///     Transaction middleware
/// </summary>
/// <typeparam name="TRequest"></typeparam>
/// <typeparam name="TResponse"></typeparam>
public class TransactionBehaviour<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
{
    private readonly IBusinessEventService _businessEventService;
    private readonly ILogger<TransactionBehaviour<TRequest, TResponse>> _logger;
    private readonly ITransactionHandler _transactionHandler;

    public TransactionBehaviour(
        ITransactionHandler transactionHandler,
        IBusinessEventService businessEventService,
        ILogger<TransactionBehaviour<TRequest, TResponse>> logger
    )
    {
        _transactionHandler = transactionHandler;
        _businessEventService = businessEventService;
        _logger = logger ?? throw new ArgumentException(nameof(ILogger));
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var typeName = request.GetType().Name;
        var result = new TransactionExecutionResult<TResponse>();

        // Rollforward if a pre-existring transaction is active
        if (_transactionHandler.HasActiveTransaction)
            return await next();

        // Embbed transaction processing into the EF execution strategy
        // https://learn.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/implement-resilient-entity-framework-core-sql-connections
        var strategy = _transactionHandler.CreateExecutionStrategy();
        await strategy.ExecuteAsync(
            async () =>
            {
                // Begin transaction
                await using var transaction = await _transactionHandler.BeginTransactionAsync(cancellationToken);
                _logger.DebugBeginTransaction(transaction.TransactionId, typeName);

                try
                {
                    // Handle the next stage logic and execute the command handler
                    result.Value = await next();

                    // Cancel eventually before commiting
                    cancellationToken.ThrowIfCancellationRequested();

                    _logger.DebugCommitTransaction(transaction.TransactionId, typeName);
                    await _transactionHandler.CommitTransactionAsync(transaction, cancellationToken);

                    // Publish integration events
                    await _businessEventService.PublishAsync(transaction.TransactionId, cancellationToken);
                }
                catch (Exception)
                {
                    await _transactionHandler.RollbackTransactionAsync(CancellationToken.None);
                    _logger.DebugRollbackTransaction(transaction.TransactionId, typeName);
                    throw;
                }
            }
        );

        return result.Value is null
            ? throw new InvalidOperationException(ErrorMessagesExtension.ExecutionStrategyDidNotLeadToAnyResult)
            : result.Value;
    }
}