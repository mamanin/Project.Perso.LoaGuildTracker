using Azure;
using Azure.Data.Tables;
using WildGrowth.Domain.Entities.Tables.Abstractions;
using WildGrowth.Persistence;
using WildGrowth.Repositories.Tables.Clients;
using WildGrowth.Repositories.Tables.Models;

namespace WildGrowth.Repositories.Tables.Abstractions;

/// <summary>
///     Represents a repository for a <see cref="ITableEntity"/>.
/// </summary>
/// <typeparam name="T"></typeparam>
public abstract class TableStorageRepository<T> where T : NotifyingTableEntity
{
    /// <summary>
    ///     Batch size for transaction operations
    /// </summary>
    private const int _operationsBatchSize = 100;

    private readonly NotifyingTableClient _client;

    protected TableStorageRepository(ITableContext context, NotifyingTableServiceClient serviceClient, string tableName)
    {
        _client = serviceClient.GetTableClient(
            context ?? throw new ArgumentNullException(nameof(context)),
            tableName ?? throw new ArgumentNullException(nameof(tableName))
        );
    }

    /// <summary>
    ///     Creates a query filter.
    /// </summary>
    /// <param name="filter"></param>
    /// <returns></returns>
    protected TableFilter CreateQueryFilter(Func<TableFilter, TableFilter> filter)
        => filter(TableFilter.CreateFilter());

    /// <summary>
    ///     Gets an entity if it exists.
    /// </summary>
    /// <param name="partitionKey"></param>
    /// <param name="rowKey"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    private Task<NullableResponse<T>> GetEntityIfExistsAsync(string partitionKey, string rowKey, CancellationToken cancellationToken = default)
        => _client.GetEntityIfExistsAsync<T>(partitionKey, rowKey, cancellationToken: cancellationToken);

    /// <summary>
    ///     Gets an entity.
    /// </summary>
    /// <param name="partitionKey"></param>
    /// <param name="rowKey"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    protected async Task<T?> GetAsync(string partitionKey, string rowKey, CancellationToken cancellationToken = default)
    {
        var result = await GetEntityIfExistsAsync(partitionKey, rowKey, cancellationToken);

        return result.HasValue
            ? result.Value
            : null;
    }

    /// <summary>
    ///     Get entities with filter.
    /// </summary>
    /// <param name="filter"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    protected IAsyncEnumerable<T> QueryAsync(string filter, CancellationToken cancellationToken = default)
        => _client.QueryAsync<T>(filter, cancellationToken: cancellationToken);

    /// <summary>
    ///     Get entities with filter.
    /// </summary>
    /// <param name="filter"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    protected IAsyncEnumerable<T> QueryAsync(TableFilter filter, CancellationToken cancellationToken = default)
        => _client.QueryAsync<T>(filter.Filter, cancellationToken: cancellationToken);

    /// <summary>
    ///     Creates a new entity.
    /// </summary>
    /// <param name="entity"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    protected Task CreateAsync(T entity, CancellationToken cancellationToken = default)
        => _client.AddEntityAsync(entity, cancellationToken);

    /// <summary>
    ///     Removes an entity.
    /// </summary>
    /// <param name="entity"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    protected Task RemoveAsync(T entity, CancellationToken cancellationToken = default)
        => _client.DeleteEntityAsync(entity, ETag.All, cancellationToken);

    /// <summary>
    ///     Executes a transaction.
    /// </summary>
    /// <param name="actionType"></param>
    /// <param name="entities"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    protected Task ExecuteTransactionAsync(TableTransactionActionType actionType, T[] entities, CancellationToken cancellationToken = default)
        => entities.Length > 0
            ? _client.SubmitTransactionAsync(
                entities.Select(e => new TableTransactionAction(actionType, e)),
                cancellationToken)
            : Task.CompletedTask;

    /// <summary>
    ///     Executes transactions.
    /// </summary>
    /// <param name="transactionActions"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    protected Task ExecuteTransactionAsync(IEnumerable<TableTransactionAction> transactionActions, CancellationToken cancellationToken = default)
        => Task.WhenAll(
            transactionActions
                .DistinctBy(e => new
                {
                    e.Entity.PartitionKey,
                    e.Entity.RowKey
                })
                .GroupBy(x => x.Entity.PartitionKey)
                .SelectMany(transactionActionsGroup =>
                    transactionActionsGroup
                        .Select((action, index) => new
                        {
                            action,
                            index
                        })
                        .GroupBy(x => x.index / _operationsBatchSize)
                        .Select(group =>
                            _client.SubmitTransactionAsync(
                                group.Select(x => x.action),
                                cancellationToken
                            )
                        )
                )
        );
}
