using Azure.Data.Tables;
using WildGrowth.Domain.Entities.Tables.Abstractions;
using WildGrowth.Infrastructure.Clients;
using WildGrowth.Repositories.Tables.Clients;

namespace WildGrowth.Infrastructure.Contexts;

/// <summary>
///     Context for interacting with a storage account.
/// </summary>
public class StorageAccountContext
{
    /// <summary>
    ///     Service for creating <see cref="TableSet{T}"/>.
    /// </summary>
    private readonly TableSetService _setService;
    
    /// <summary>
    ///     Dictionary of <see cref="ITableSet"/> for the specified tables.
    /// </summary>
    private Dictionary<(string TableName, Type Type), ITableSet>? _tables;
    
    /// <summary>
    ///     Gets registered the <see cref="ITableSet"/>.
    /// </summary>
    protected IEnumerable<ITableSet> TablesSets => (_tables ?? []).Values;

    /// <summary>
    ///     Initializes a new instance of the <see cref="StorageAccountContext"/> class.
    /// </summary>
    /// <param name="tableSetService"></param>
    protected StorageAccountContext(TableSetService tableSetService)
    {
        _setService = tableSetService;
    }

    /// <summary>
    ///     Gets a <see cref="ITableSet{T}"/> for the specified table.
    /// </summary>
    /// <param name="tableName"></param>
    /// <typeparam name="TEntity"></typeparam>
    /// <returns></returns>
    protected ITableSet<TEntity> Set<TEntity>(string tableName) where TEntity : class, ITableEntity
        => GetOrAddSet<TEntity>(tableName);

    /// <summary>
    ///     Gets or create <see cref="ITableSet{T}"/> for the specified table.
    /// </summary>
    /// <param name="tableName"></param>
    /// <typeparam name="TEntity"></typeparam>
    /// <returns></returns>
    private ITableSet<TEntity> GetOrAddSet<TEntity>(string tableName) where TEntity : class, ITableEntity
    {
        _tables ??= [];

        if (_tables.TryGetValue((tableName, typeof(TEntity)), out var table))
            return (ITableSet<TEntity>)table;

        table = _setService.GetTableClient<TEntity>(tableName);
        _tables[(tableName, typeof(TEntity))] = table;

        return (ITableSet<TEntity>)table;
    }

    /// <summary>
    ///     Submits the registered transaction actions.
    /// </summary>
    /// <param name="cancellationToken"></param>
    protected async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        _tables ??= [];

        foreach (var (_, set) in _tables)
        {
            if (!set.HasTransaction())
                continue;
                
            await set.SaveChangesAsync(cancellationToken);
        }
    }
}
