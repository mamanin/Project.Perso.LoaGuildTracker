using Azure;
using Azure.Core;
using Azure.Data.Tables;
using WildGrowth.Core.TableSet.Abstractions;
using WildGrowth.Core.TableSet.Extensions;
using WildGrowth.Core.TableSet.Models;

namespace WildGrowth.Core.TableSet;

/// <summary>
///     Client for interacting with a <see cref="TableClient" /> using <see cref="TableTransactionAction" />s.
/// </summary>
/// <typeparam name="T"></typeparam>
public sealed class TableSet<T> : TableClient, ITableSet<T> where T : class, ITableEntity
{
    /// <summary>
    ///     The operations batch size.
    /// </summary>
    /// <remarks>
    ///     The <see cref="TableClient" /> supports a maximum of 100 operations per transaction.
    ///     See the
    ///     <see href="https://learn.microsoft.com/en-us/rest/api/storageservices/performing-entity-group-transactions">
    ///         Microsoft table storage transaction documentation
    ///     </see>
    ///     for more information.
    /// </remarks>
    private const int _operationsBatchSize = 100;

    /// <summary>
    ///     Initializes a new instance of the <see cref="TableSet{T}" /> class.
    /// </summary>
    /// <param name="endpoint"></param>
    /// <param name="tableName"></param>
    /// <param name="credential"></param>
    /// <param name="options"></param>
    /// <exception cref="ArgumentException"></exception>
    private TableSet(Uri endpoint, string tableName, TokenCredential credential, TableClientOptions? options = null)
        : base(endpoint, tableName, credential, options) { }

    /// <summary>
    ///     The transaction actions to be submitted.
    /// </summary>
    private TransactionActionCollection _transactionActions { get; } = [];

    /// <inheritdoc />
    public bool HasTransactionActions => _transactionActions.Any;

    /// <inheritdoc />
    public IEnumerable<ITableEntity> Entities => _transactionActions.Items;

    /// <inheritdoc />
    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        => Task.WhenAll(
            _transactionActions
                .DistinctTransactionActionsByPrimaryKey()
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

    /// <summary>
    ///     Creates a new instance of the <see cref="TableSet{T}" /> class.
    /// </summary>
    /// <param name="endpoint"></param>
    /// <param name="tableName"></param>
    /// <param name="credential"></param>
    /// <param name="options"></param>
    /// <typeparam name="TEntity"></typeparam>
    /// <returns></returns>
    public static TableSet<TEntity> Create<TEntity>(Uri endpoint, string tableName, TokenCredential credential, TableClientOptions? options = null)
        where TEntity : class, ITableEntity
        => new(endpoint, tableName, credential, options);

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

    /// <summary>
    ///     Registers an action to be executed in a transaction.
    /// </summary>
    /// <param name="transactionAction"></param>
    /// <returns></returns>
    /// <exception cref="NotImplementedException"></exception>
    private void RegisterAction(TableTransactionAction transactionAction)
        => _transactionActions.Add(transactionAction);

    /// <inheritdoc />
    public void Create(T entity)
        => RegisterAction(TableTransactionActionType.Add, entity);

    /// <inheritdoc />
    public void Update(T entity)
        => RegisterAction(TableTransactionActionType.UpsertReplace, entity);

    /// <inheritdoc />
    public void Remove(T entity)
        => RegisterAction(TableTransactionActionType.Delete, entity);

    /// <inheritdoc />
    public void RegisterAction(TableTransactionActionType actionType, T entity)
        => RegisterAction(new TableTransactionAction(actionType, entity));

    /// <summary>
    ///     Registers actions to be executed in a transaction.
    /// </summary>
    /// <param name="transactionActions"></param>
    private void RegisterActions(IEnumerable<TableTransactionAction> transactionActions)
        => _transactionActions.AddRange(transactionActions);

    /// <inheritdoc />
    public void RegisterActions(TableTransactionActionType actionType, IEnumerable<T> entities)
        => RegisterActions(entities.Select(entity => new TableTransactionAction(actionType, entity)));

    #endregion

    #region Dispose

    /// <summary>
    ///     Indicates whether the resources used by the <see cref="TableSet{T}" /> have been disposed.
    /// </summary>
    private bool _disposed;

    /// <inheritdoc />
    public void Dispose()
        => Dispose(true);

    /// <summary>
    ///     Disposes the resources used by the <see cref="TableSet{T}" />.
    /// </summary>
    /// <param name="disposing"></param>
    private void Dispose(bool disposing)
    {
        if (_disposed)
            return;

        if (disposing)
            _transactionActions.Dispose();

        _disposed = true;
    }

    #endregion
}
