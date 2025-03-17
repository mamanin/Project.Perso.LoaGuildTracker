using Azure.Data.Tables;
using WildGrowth.Domain.Entities.Tables.Abstractions;

namespace WildGrowth.Infrastructure.Clients;

/// <summary>
///     Override of <see cref="TableServiceClient"/> that provides a method to get a <see cref="TableSet{T}"/>.
/// </summary>
public class TableSetService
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
    ///     Initializes a new instance of the <see cref="TableSetService"/> class.
    /// </summary>
    /// <param name="connectionString"></param>
    /// <param name="options"></param>
    public TableSetService(string connectionString, TableClientOptions options = null!)
    {
        _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        _options = options ?? throw new ArgumentNullException(nameof(options));
    }

    /// <summary>
    ///     Gets a <see cref="TableSet{T}"/> for the specified table.
    /// </summary>
    /// <param name="tableName"></param>
    /// <returns></returns>
    public TableSet<T> GetTableClient<T>(string tableName) where T : NotifyingTableEntity
        => TableSet<T>.Create<T>(_connectionString, tableName, _options);
}
