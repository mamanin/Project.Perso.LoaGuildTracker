using System.Runtime.CompilerServices;
using Azure;
using Azure.Data.Tables;
using Microsoft.Azure.Cosmos.Serialization.HybridRow.Schemas;
using WildGrowth.Persistence;
using WildGrowth.Repositories.Tables.Clients;

namespace WildGrowth.Repositories.Tables.Abstractions;

/// <summary>
///     Represents a repository for a <see cref="ITableEntity"/>.
/// </summary>
/// <typeparam name="T"></typeparam>
public abstract class TableStorageRepository<T> where T : class, ITableEntity
{
    /// <summary>
    ///     Client for the table.
    /// </summary>
    protected readonly NotifyingTableClient _client;

    protected TableStorageRepository(ITableContext context, NotifyingTableServiceClient serviceClient, string tableName)
    {
        _client = serviceClient.GetTableClient(context, tableName);
    }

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
    ///     Checks if an entity exists.
    /// </summary>
    /// <param name="partitionKey"></param>
    /// <param name="rowKey"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    protected async Task<bool> CheckIfExistsAsync(string partitionKey, string rowKey, CancellationToken cancellationToken = default)
    {
        var result = await GetEntityIfExistsAsync(partitionKey, rowKey, cancellationToken);

        return result.HasValue;
    }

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
    ///     Get all entities with given partition key.
    /// </summary>
    /// <param name="partitionKey"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    protected async IAsyncEnumerable<T> GetByPartitionKeyAsync(string partitionKey, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var query = _client.QueryAsync<T>(x => x.PartitionKey == partitionKey, cancellationToken: cancellationToken);

        await foreach (var row in query)
        {
            yield return row;
        }
    }

    /// <summary>
    ///     Get all entities with given partition key and row keys.
    /// </summary>
    /// <param name="partitionKey"></param>
    /// <param name="rowKeys"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    protected async IAsyncEnumerable<T> GetPartitionItemsAsync(string partitionKey, string[] rowKeys, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var filter = $"{nameof(TableEntity.PartitionKey)} eq '{partitionKey}' and ({string.Join(" or ", rowKeys.Select(rowKey => $"{nameof(TableEntity.RowKey)} eq '{rowKey}'"))})";
        
        var query = _client.QueryAsync<T>(filter, cancellationToken: cancellationToken);

        await foreach (var row in query)
        {
            yield return row;
        }
    }

    /// <summary>
    ///     Get all entities with given row key.
    /// </summary>
    /// <param name="rowKey"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    protected async IAsyncEnumerable<T> GetByRowKeyAsync(string rowKey, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var query = _client.QueryAsync<T>(x => x.RowKey == rowKey, cancellationToken: cancellationToken);
        
        await foreach (var row in query)
        {
            yield return row;
        }
    }

    /// <summary>
    ///     Gets an entity with filter.
    /// </summary>
    /// <param name="filter"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    protected async Task<T?> GetOneWithFilterAsync(string filter, CancellationToken cancellationToken = default)
        => await _client
            .QueryAsync<T>(filter, cancellationToken: cancellationToken)
            .SingleOrDefaultAsync(cancellationToken: cancellationToken);

    /// <summary>
    ///     Gets entities with filter.
    /// </summary>
    /// <param name="filter"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    protected async Task<IEnumerable<T>> GetWithFilterAsync(string filter, CancellationToken cancellationToken = default)
        => await _client
            .QueryAsync<T>(filter, cancellationToken: cancellationToken)
            .ToArrayAsync(cancellationToken: cancellationToken);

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
    /// <param name="partitionKey"></param>
    /// <param name="rowKey"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    protected Task RemoveAsync(string partitionKey, string rowKey, CancellationToken cancellationToken = default)
        => _client.DeleteEntityAsync(partitionKey, rowKey, ETag.All, cancellationToken);

    /// <summary>
    ///     Executes a transaction.
    /// </summary>
    /// <param name="actionType"></param>
    /// <param name="entities"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    protected Task ExecuteTransactionAsync(TableTransactionActionType actionType, T[] entities, CancellationToken cancellationToken = default)
        => _client.SubmitTransactionAsync(
            entities.Select(e => new TableTransactionAction(actionType, e)), 
            cancellationToken);
}
