using Azure;
using Azure.Data.Tables;
using WildGrowth.Domain.Entities.Abstractions;
using WildGrowth.Domain.Entities.Tables.Abstractions;
using WildGrowth.Persistence;

namespace WildGrowth.Repositories.Tables.Clients;

/// <summary>
///     Table client that notifies the <see cref="ITableContext"/> of new entities.
/// </summary>
public class NotifyingTableClient : TableClient 
{
    /// <summary>
    ///     The context.
    /// </summary>
    private readonly ITableContext _context;

    /// <summary>
    ///     Initializes a new instance of the <see cref="NotifyingTableClient"/> class.
    /// </summary>
    /// <param name="context"></param>
    /// <param name="connectionString"></param>
    /// <param name="tableName"></param>
    /// <param name="options"></param>
    /// <exception cref="ArgumentException"></exception>
    public NotifyingTableClient(ITableContext context, string connectionString, string tableName, TableClientOptions options = null!)
        : base(connectionString, tableName, options)
    {
        _context = context ?? throw new ArgumentException(nameof(ITableContext));
    }

    /// <summary>
    ///     Add an entity to the table.
    /// </summary>
    /// <param name="entity"></param>
    /// <param name="cancellationToken"></param>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public override Task<Response> AddEntityAsync<T>(T entity, CancellationToken cancellationToken = default)
        => HandleOperationResult(
            () => base.AddEntityAsync(entity, cancellationToken),
            entity
        );

    /// <summary>
    ///     Delete an entity from the table.
    /// </summary>
    /// <param name="entity"></param>
    /// <param name="ifMatch"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public override Task<Response> DeleteEntityAsync(ITableEntity entity, ETag ifMatch = default, CancellationToken cancellationToken = default)
        => HandleOperationResult(
            () => base.DeleteEntityAsync(entity, ifMatch, cancellationToken),
            entity
        );

    /// <summary>
    ///     Submit a transaction to the table.
    /// </summary>
    /// <param name="transactionActions"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public override Task<Response<IReadOnlyList<Response>>> SubmitTransactionAsync(
        IEnumerable<TableTransactionAction> transactionActions,
        CancellationToken cancellationToken = default)
        => HandleOperationResult(
            () => base.SubmitTransactionAsync(transactionActions, cancellationToken),
            transactionActions.Select(ta => ta.Entity)
        );

    /// <summary>
    ///     Handles the result of an operation by registering the events if the operation was successful.
    /// </summary>
    /// <param name="operation"></param>
    /// <param name="entity"></param>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    private async Task<Response> HandleOperationResult<T>(Func<Task<Response>> operation, T entity)
    {
        if (entity is not NotifyingTableEntity notifyingTableEntity)
            throw new InvalidOperationException($"The entity must be of type {nameof(NotifyingTableEntity)}.");
        
        var response = await operation();
        
        if (!response.IsError)
            _context.RegisterEvents(notifyingTableEntity);

        return response;
    }

    /// <summary>
    ///     Handles the result of an operation by registering the events if the operation was successful.
    /// </summary>
    /// <param name="operation"></param>
    /// <param name="entities"></param>
    /// <typeparam name="T"></typeparam>
    /// <typeparam name="TOut"></typeparam>
    /// <returns></returns>
    private async Task<Response<TOut>> HandleOperationResult<T, TOut>(Func<Task<Response<TOut>>> operation, IEnumerable<T> entities)
    {
        var response = await operation();
        
        if (!response.GetRawResponse().IsError)
            entities
                .OfType<NotifyingTableEntity>()
                .ToList()
                .ForEach(entity => _context.RegisterEvents(entity));

        return response;
    }
}
