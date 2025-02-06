using Azure.Data.Tables;
using WildGrowth.Persistence;

namespace WildGrowth.Repositories.Tables.Clients;

/// <summary>
///     Override of <see cref="TableServiceClient"/> that provides a method to get a <see cref="NotifyingTableClient"/>.
/// </summary>
public class NotifyingTableServiceClient
{
    /// <summary>
    ///     The connection string used to connect to the Azure Table Service.
    /// </summary>
    private readonly string _connectionString;

    /// <summary>
    ///     The options used to configure the requests sent to the Azure Table Service.
    /// </summary>
    private readonly TableClientOptions _options;

    /// <summary>
    ///     Initializes a new instance of the <see cref="NotifyingTableServiceClient"/> class.
    /// </summary>
    /// <param name="connectionString"></param>
    /// <param name="options"></param>
    public NotifyingTableServiceClient(string connectionString, TableClientOptions options = null!)
    {
        _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        _options = options ?? throw new ArgumentNullException(nameof(options));
    }

    /// <summary>
    ///     Gets a <see cref="NotifyingTableClient"/> for the specified table.
    /// </summary>
    /// <param name="context"></param>
    /// <param name="tableName"></param>
    /// <returns></returns>
    public NotifyingTableClient GetTableClient(ITableContext context, string tableName)
        => new(context, _connectionString, tableName, _options);
}
