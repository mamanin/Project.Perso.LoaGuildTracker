using Azure;
using Azure.Data.Tables;
using WildGrowth.Domain.Entities.Abstractions;
using WildGrowth.Domain.Entities.Tables.Abstractions;
using WildGrowth.Domain.Events.Abstractions;
using WildGrowth.Repositories.Tables.Clients;

namespace WildGrowth.Infrastructure.Clients;

/// <summary>
///     Client for interacting with a <see cref="TableClient"/> using <see cref="TableTransactionAction"/>s.
/// </summary>
/// <typeparam name="T"></typeparam>
public class TableSet<T> : TableClient, ITableSet<T> where T : NotifyingTableEntity
{ 
    /// <summary>
    ///     The operations batch size.
    /// </summary>
    private const int _operationsBatchSize = 100;
    
    /// <summary>
    ///     The transaction actions to be submitted.
    /// </summary>
    private List<TableTransactionAction> _transactionActions { get; } = [];
    
    public IEnumerable<IDomainEvent> DomainEvents => _transactionActions
        .Select(action => ((NotifyingTableEntity)action.Entity).DomainEvents)
        .SelectMany(x => x);
    
    /// <summary>
    ///     Initializes a new instance of the <see cref="TableSet{T}"/> class.
    /// </summary>
    /// <param name="connectionString"></param>
    /// <param name="tableName"></param>
    /// <param name="options"></param>
    /// <exception cref="ArgumentException"></exception>
    private TableSet(string connectionString, string tableName, TableClientOptions? options = null)
        : base(connectionString, tableName, options)
    { }
    
    /// <summary>
    ///     Creates a new instance of the <see cref="TableSet{T}"/> class.
    /// </summary>
    /// <param name="connectionString"></param>
    /// <param name="tableName"></param>
    /// <param name="options"></param>
    /// <typeparam name="TEntity"></typeparam>
    /// <returns></returns>
    public static TableSet<TEntity> Create<TEntity>(string connectionString, string tableName, TableClientOptions? options = null) where TEntity : NotifyingTableEntity
        => new(connectionString, tableName, options);

    #region Get Methods

    /// <summary>
    ///     Gets an entity if it exists.
    /// </summary>
    /// <param name="partitionKey"></param>
    /// <param name="rowKey"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    private Task<NullableResponse<T>> GetEntityIfExistsAsync(string partitionKey, string rowKey, CancellationToken cancellationToken = default)
        => GetEntityIfExistsAsync<T>(partitionKey, rowKey, cancellationToken: cancellationToken);

    /// <inheritdoc />
    public async Task<T?> GetAsync(string partitionKey, string rowKey, CancellationToken cancellationToken = default)
    {
        var result = await GetEntityIfExistsAsync(partitionKey, rowKey, cancellationToken);

        return result.HasValue
            ? result.Value
            : null;
    }

    /// <inheritdoc />
    public IAsyncEnumerable<T> QueryAsync(string filter, CancellationToken cancellationToken = default)
        => base.QueryAsync<T>(filter, cancellationToken: cancellationToken);

    #endregion

    #region Action Methods

    /// <inheritdoc />
    public void Create(T entity)
        => RegisterAction(TableTransactionActionType.UpsertReplace, entity);

    /// <inheritdoc />
    public void Remove(T entity)
        => RegisterAction(TableTransactionActionType.Delete, entity);

    /// <summary>
    ///     Registers an action to be executed in a transaction.
    /// </summary>
    /// <param name="transactionAction"></param>
    /// <returns></returns>
    /// <exception cref="NotImplementedException"></exception>
    private void RegisterAction(TableTransactionAction transactionAction)
        => _transactionActions.Add(transactionAction);
    
    /// <summary>
    ///     Registers an action to be executed in a transaction.
    /// </summary>
    /// <param name="actionType"></param>
    /// <param name="entity"></param>
    /// <returns></returns>
    /// <exception cref="NotImplementedException"></exception>
    private void RegisterAction(TableTransactionActionType actionType, T entity)
        => RegisterAction(new TableTransactionAction(actionType, entity));

    /// <inheritdoc />
    public void RegisterActions(IEnumerable<TableTransactionAction> transactionActions)
        => _transactionActions.AddRange(transactionActions);

    /// <inheritdoc />
    public void RegisterActions(TableTransactionActionType actionType, IEnumerable<T> entities)
        => RegisterActions(entities.Select(entity => new TableTransactionAction(actionType, entity)));

    #endregion

    /// <inheritdoc />
    public bool HasTransaction()
        => _transactionActions.Count != 0; 
    
    /// <inheritdoc />
    public void ClearDomainEvents()
        => _transactionActions.ForEach(action => (action.Entity as DomainEntity)!.DomainEvents.Clear());

    /// <inheritdoc />
    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        => Task.WhenAll(
            _transactionActions
                .DistinctBy(e => new // TODO: add a custom comparer 
                {
                    e.Entity.PartitionKey,
                    e.Entity.RowKey
                })
                .GroupBy(x => x.Entity.PartitionKey)
                .SelectMany(transactionActionsGroup =>
                    transactionActionsGroup
                        .Select((action, index) => (action, index))
                        .GroupBy(x => x.index / _operationsBatchSize)
                        .Select(group =>
                            SubmitTransactionAsync(
                                group.Select(x => x.action),
                                cancellationToken
                            )
                        )
                )
        );
}
