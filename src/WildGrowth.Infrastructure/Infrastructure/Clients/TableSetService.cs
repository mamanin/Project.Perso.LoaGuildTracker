using Azure.Core;
using Azure.Data.Tables;

namespace WildGrowth.Infrastructure.Clients;

/// <summary>
///     Override of <see cref="TableServiceClient"/> that provides a method to get a <see cref="TableSet{T}"/>.
/// </summary>
public class TableSetService
{
    /// <summary>
    ///     The url of the Azure Table Service endpoint.
    /// </summary>
    private readonly Uri _endpoint;
    
    /// <summary>
    ///     The credential used to authenticate requests sent to the Azure Table Service.
    /// </summary>
    private readonly TokenCredential _credential;

    /// <summary>
    ///     The options used to configure the requests sent to the Azure Table Service.
    /// </summary>
    private readonly TableClientOptions _options;

    /// <summary>
    ///     Initializes a new instance of the <see cref="TableSetService"/> class.
    /// </summary>
    /// <param name="endpoint"></param>
    /// <param name="credential"></param>
    /// <param name="options"></param>
    public TableSetService(Uri endpoint, TokenCredential credential, TableClientOptions options = null!)
    {
        _endpoint = endpoint ?? throw new ArgumentNullException(nameof(endpoint));
        _credential = credential ?? throw new ArgumentNullException(nameof(credential));
        _options = options ?? throw new ArgumentNullException(nameof(options));
    }

    /// <summary>
    ///     Gets a <see cref="TableSet{T}"/> for the specified table.
    /// </summary>
    /// <param name="tableName"></param>
    /// <returns></returns>
    public TableSet<T> GetTableClient<T>(string tableName) where T : class, ITableEntity
        => TableSet<T>.Create<T>(_endpoint, tableName, _credential, _options);
}
