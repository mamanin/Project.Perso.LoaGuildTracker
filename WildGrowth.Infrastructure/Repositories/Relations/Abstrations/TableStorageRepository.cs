using Azure.Data.Tables;

namespace WildGrowth.Infrastructure.Repositories.Relations.Abstrations;

/// <summary>
///     Represents a repository for a <see cref="ITableEntity"/>.
/// </summary>
/// <typeparam name="T"></typeparam>
public abstract class TableStorageRepository<T>
    where T : ITableEntity
{
    /// <summary>
    ///     Client for the table.
    /// </summary>
    private readonly TableClient _client;

    protected TableStorageRepository(string tableName, TableServiceClient serviceClient)
    {
        _client = serviceClient.GetTableClient(tableName);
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
