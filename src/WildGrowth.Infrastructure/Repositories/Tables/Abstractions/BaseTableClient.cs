using Azure;
using Azure.Data.Tables;

namespace WildGrowth.Repositories.Tables.Abstractions;

/// <summary>
///     Base class for <see cref="TableClient"/>
/// </summary>
public abstract class BaseTableClient
{
    protected readonly TableClient _client;

    protected BaseTableClient(TableServiceClient serviceClient, string tableName)
    {
        _client = serviceClient.GetTableClient(tableName) ?? throw new ArgumentNullException(nameof(serviceClient));
    }
    
    /// <summary>
    ///     Attempt to add a new <see cref="TEntity"/> to the table.
    ///     Returns false if an entity with the same PartitionKey and RowKey already exists.
    /// </summary>
    /// <param name="entity"></param>
    /// <param name="cancellationToken"></param>
    /// <typeparam name="TEntity"></typeparam>
    /// <returns></returns>
    protected async Task<bool> TryAddAsync<TEntity>(TEntity entity, CancellationToken cancellationToken = default) where TEntity : ITableEntity
    {
        try
        {
            await _client.AddEntityAsync(entity, cancellationToken);
            return true;
        }
        catch (RequestFailedException ex) when (ex.Status == 409)
        {
            return false;
        }
    }

    /// <summary>
    ///     Update an existing <see cref="TEntity"/> in the table.
    /// </summary>
    /// <param name="entity"></param>
    /// <param name="cancellationToken"></param>
    /// <typeparam name="TEntity"></typeparam>
    protected async Task ReplaceAsync<TEntity>(TEntity entity, CancellationToken cancellationToken = default) where TEntity : ITableEntity
        => await _client.UpdateEntityAsync(entity, ETag.All, TableUpdateMode.Replace, cancellationToken);
}
