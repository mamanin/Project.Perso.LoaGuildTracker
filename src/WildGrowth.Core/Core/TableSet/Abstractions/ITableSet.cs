using Azure.Data.Tables;

namespace WildGrowth.Core.TableSet.Abstractions;

/// <summary>
///     Interface for interacting with a <see cref="TableClient"/> using <see cref="TableTransactionAction"/>s.
/// </summary>
public interface ITableSet
{
    /// <summary>
    ///     Checks if the client has a transaction.
    /// </summary>
    bool HasTransactionActions { get; }

    /// <summary>
    ///     The entities to be submitted in a transaction.
    /// </summary>
    IEnumerable<ITableEntity> Entities { get; }

    /// <summary>
    ///     Submits the registered transaction actions.
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}

/// <summary>
///     Interface for interacting with a <see cref="TableClient"/> using <see cref="TableTransactionAction"/>s.
/// </summary>
/// <typeparam name="T"></typeparam>
public interface ITableSet<T> : ITableSet where T : class, ITableEntity
{
    /// <summary>
    ///     Gets an entity.
    /// </summary>
    /// <param name="partitionKey"></param>
    /// <param name="rowKey"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<T?> FindAsync(string partitionKey, string rowKey, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Queries entities.
    /// </summary>
    /// <param name="filter"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    IAsyncEnumerable<T> QueryAsync(string filter, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Creates an entity.
    /// </summary>
    /// <param name="entity"></param>
    /// <returns></returns>
    void Create(T entity);

    /// <summary>
    ///     Upsert an entity.
    /// </summary>
    /// <param name="entity"></param>
    /// <returns></returns>
    void Upsert(T entity);

    /// <summary>
    ///     Updates an entity.
    /// </summary>
    /// <param name="entity"></param>
    void Update(T entity);

    /// <summary>
    ///     Removes an entity.
    /// </summary>
    /// <param name="entity"></param>
    /// <returns></returns>
    void Remove(T entity);

    /// <summary>
    ///     Registers an action to be executed in a transaction.
    /// </summary>
    /// <param name="actionType"></param>
    /// <param name="entity"></param>
    public void RegisterAction(TableTransactionActionType actionType, T entity);

    /// <summary>
    ///     Registers actions to be executed in a transaction.
    /// </summary>
    /// <param name="actionType"></param>
    /// <param name="entities"></param>
    /// <returns></returns>
    void RegisterActions(TableTransactionActionType actionType, IEnumerable<T> entities);
}
