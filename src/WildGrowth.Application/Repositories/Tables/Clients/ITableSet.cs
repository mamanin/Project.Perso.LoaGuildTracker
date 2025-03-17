using Azure.Data.Tables;
using WildGrowth.Domain.Entities.Tables.Abstractions;
using WildGrowth.Domain.Events.Abstractions;

namespace WildGrowth.Repositories.Tables.Clients;

/// <summary>
///     Interface for interacting with a <see cref="TableClient"/> using <see cref="TableTransactionAction"/>s.
/// </summary>
public interface ITableSet
{
    /// <summary>
    ///     Collection of <see cref="DomainEvent"/> in the transaction.
    /// </summary>
    IEnumerable<IDomainEvent> DomainEvents { get; }
    
    /// <summary>
    ///     Checks if the client has a transaction.
    /// </summary>
    bool HasTransaction();
    
    /// <summary>
    ///     Clears the <see cref="DomainEvent"/>.
    /// </summary>
    void ClearDomainEvents();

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
public interface ITableSet<T> : ITableSet where T : NotifyingTableEntity
{
    /// <summary>
    ///     Gets an entity.
    /// </summary>
    /// <param name="partitionKey"></param>
    /// <param name="rowKey"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<T?> GetAsync(string partitionKey, string rowKey, CancellationToken cancellationToken = default);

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
    ///     Removes an entity.
    /// </summary>
    /// <param name="entity"></param>
    /// <returns></returns>
    void Remove(T entity);

    /// <summary>
    ///     Registers actions to be executed in a transaction.
    /// </summary>
    /// <param name="actionType"></param>
    /// <param name="entities"></param>
    /// <returns></returns>
    void RegisterActions(TableTransactionActionType actionType, IEnumerable<T> entities);

    /// <summary>
    ///     Registers actions to be executed in a transaction.
    /// </summary>
    /// <param name="transactionActions"></param>
    /// <returns></returns>
    void RegisterActions(IEnumerable<TableTransactionAction> transactionActions);
}
