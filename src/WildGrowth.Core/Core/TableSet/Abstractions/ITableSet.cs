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
    ///     Creates many entities.
    /// </summary>
    /// <param name="entities"></param>
    /// <returns></returns>
    void CreateMany(IEnumerable<T> entities);

    /// <summary>
    ///     Upsert an entity.
    /// </summary>
    /// <param name="entity"></param>
    /// <returns></returns>
    void Upsert(T entity);

    /// <summary>
    ///     Upsert many entities.
    /// </summary>
    /// <param name="entities"></param>
    /// <returns></returns>
    void UpsertMany(IEnumerable<T> entities);

    /// <summary>
    ///     Updates an entity.
    /// </summary>
    /// <param name="entity"></param>
    void Update(T entity);

    /// <summary>
    ///     Update many entities.
    /// </summary>
    /// <param name="entities"></param>
    /// <returns></returns>
    void UpdateMany(IEnumerable<T> entities);

    /// <summary>
    ///     Removes an entity.
    /// </summary>
    /// <param name="entity"></param>
    /// <returns></returns>
    void Remove(T entity);

    /// <summary>
    ///     Remove many entities.
    /// </summary>
    /// <param name="entities"></param>
    /// <returns></returns>
    void RemoveMany(IEnumerable<T> entities);
}
