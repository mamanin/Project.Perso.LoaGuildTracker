using Azure;
using Azure.Data.Tables;
using WildGrowth.Application.Persistence;

namespace WildGrowth.Infrastructure.Repositories.Tables.Clients;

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
        => HandleOperationResult(() => base.AddEntityAsync(entity, cancellationToken), entity);
    
    /// <summary>
    ///     Handles the result of an operation by registering the events if the operation was successful.
    /// </summary>
    /// <param name="operation"></param>
    /// <param name="entity"></param>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    private async Task<Response> HandleOperationResult<T>(Func<Task<Response>> operation, T entity)
    {
        var response = await operation();
        
        if (!response.IsError)
            _context.RegisterEvents(entity);

        return response;
    }
    
    // TODO: try:
    // private override async Task SubmitTransactionAsync(IEnumerable<TableTransactionAction> transactions, CancellationToken cancellationToken = default)
    // {
    //     var response = await base.SubmitTransactionAsync(transactions, cancellationToken);
    // }

    // TODO: Implement the update and delete methods.
}
