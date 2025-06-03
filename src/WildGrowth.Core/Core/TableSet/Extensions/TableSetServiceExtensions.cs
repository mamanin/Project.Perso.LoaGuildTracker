using Azure.Core;
using Azure.Core.Extensions;
using Azure.Data.Tables;
using WildGrowth.Core.TableSet.Services;

namespace WildGrowth.Core.TableSet.Extensions;

/// <summary>
///     Extension methods for <see cref="TableSetService" />.
/// </summary>
public static class TableSetServiceExtensions
{
    /// <summary>
    ///     Adds a <see cref="TableSetService" /> to the <see cref="IAzureClientBuilder{TClient,TOptions}" />.
    /// </summary>
    /// <param name="builder"></param>
    /// <param name="endpoint"></param>
    /// <param name="credential"></param>
    /// <typeparam name="TBuilder"></typeparam>
    public static void AddTableSetServiceClient<TBuilder>(this TBuilder builder, Uri endpoint, TokenCredential credential)
        where TBuilder : IAzureClientFactoryBuilder
    {
        builder.RegisterClientFactory<TableSetService, TableClientOptions>(options => new TableSetService(endpoint, credential, options));
    }
}
