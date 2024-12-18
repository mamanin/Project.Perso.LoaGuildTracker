using Azure.Data.Tables;
using WildGrowth.Application.Contexts;
using WildGrowth.Infrastructure.Clients;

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
    private readonly NotifyingTableClient _client;

    protected TableStorageRepository(ITableContext context, NotifyingTableServiceClient serviceClient, string tableName)
    {
        _client = serviceClient.GetTableClient(context, tableName);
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
