using Azure.Data.Tables;
using WildGrowth.Core.TableSet.Abstractions;
using WildGrowth.Core.TableSet.Services;

namespace WildGrowth.Core.TableSet.Contexts;

/// <summary>
///     Context for interacting with a storage account.
/// </summary>
public class StorageAccountContext : IDisposable
{
    /// <summary>
    ///     Service for creating <see cref="TableSet{T}"/>.
    /// </summary>
    private readonly TableSetService _setService;

    /// <summary>
    ///     Dictionary of <see cref="ITableSet"/> for the specified tables.
    /// </summary>
    private Dictionary<(string TableName, Type Type), ITableSet>? _tables; // TODO: TableSetCollection += Dispose

    /// <summary>
    ///     Initializes a new instance of the <see cref="StorageAccountContext"/> class.
    /// </summary>
    /// <param name="tableSetService"></param>
    protected StorageAccountContext(TableSetService tableSetService)
    {
        _setService = tableSetService ?? throw new ArgumentNullException(nameof(tableSetService));
    }

    /// <summary>
    ///     Gets registered the <see cref="ITableSet"/>.
    /// </summary>
    protected ICollection<ITableSet> TablesSets => (_tables ?? []).Values;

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
    protected async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        _tables ??= [];

        foreach (var (_, set) in _tables)
        {
            if (!set.HasTransactionActions)
                continue;

            await set.SaveChangesAsync(cancellationToken);
        }

        return 1; // TODO: return number of affected rows
    }

    #region Dispose

    /// <summary>
    ///     Indicates whether the resources used by the <see cref="StorageAccountContext"/> have been disposed.
    /// </summary>
    private bool _disposed;

    /// <inheritdoc />
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>
    ///     Disposes the resources used by the <see cref="TableSet{T}"/>.
    /// </summary>
    /// <param name="disposing"></param>
    private void Dispose(bool disposing)
    {
        if (_disposed)
            return;

        if (disposing)
        {
            // TODO: use collection of TableSet
            foreach (var set in TablesSets)
                set.Dispose();
        }

        _disposed = true;
    }

    #endregion
}
