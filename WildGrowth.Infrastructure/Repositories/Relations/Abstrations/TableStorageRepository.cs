using Azure.Data.Tables;
using WildGrowth.Application.Contexts;
using WildGrowth.Infrastructure.Clients;

namespace WildGrowth.Infrastructure.Repositories.Relations.Abstrations;

/// <summary>
///     Represents a repository for a <see cref="ITableEntity"/>.
/// </summary>
/// <typeparam name="T"></typeparam>
public abstract class TableStorageRepository<T>
    where T : class, ITableEntity
{
    /// <summary>
    ///     Client for the table.
    /// </summary>
    private readonly NotifyingTableClient _client;

    protected TableStorageRepository(ITableContext context, NotifyingTableServiceClient serviceClient, string tableName)
    {
        _client = serviceClient.GetTableClient(context, tableName);
    }

    /// <summary>
    ///     Gets an entity.
    /// </summary>
    /// <param name="partitionKey"></param>
    /// <param name="rowKey"></param>
    /// <returns></returns>
    protected async Task<T?> GetAsync(string partitionKey, string rowKey)
        => await _client.GetEntityAsync<T?>(partitionKey, rowKey);

    /// <summary>
    ///     Checks if an entity exists.
    /// </summary>
    /// <param name="partitionKey"></param>
    /// <param name="rowKey"></param>
    /// <returns></returns>
    protected async Task<bool> CheckIfExistsAsync(string partitionKey, string rowKey)
    {
        var item = await _client.GetEntityIfExistsAsync<T>(partitionKey, rowKey);
        
        return item.HasValue;
    }

    /// <summary>
    ///     Creates a new entity.
    /// </summary>
    /// <param name="entity"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    protected Task CreateAsync(T entity, CancellationToken cancellationToken = default!)
        => _client.AddEntityAsync(entity, cancellationToken);
}
