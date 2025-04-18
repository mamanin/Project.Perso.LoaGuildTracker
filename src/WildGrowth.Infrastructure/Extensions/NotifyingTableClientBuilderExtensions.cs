using Azure.Core;
using Azure.Core.Extensions;
using Azure.Data.Tables;
using WildGrowth.Infrastructure.Clients;

namespace WildGrowth.Extensions;

/// <summary>
///     Extension methods to add <see cref="TableSetService"/> to the <see cref="IAzureClientBuilder{TClient, TOptions}"/>.
/// </summary>
public static class TableClientBuilderExtensions
{
    /// <summary>
    ///     Adds a <see cref="TableSetService"/> to the <see cref="IAzureClientBuilder{TClient, TOptions}"/>.
    /// </summary>
    /// <param name="builder"></param>
    /// <param name="endpoint"></param>
    /// <param name="credential"></param>
    /// <typeparam name="TBuilder"></typeparam>
    /// <returns></returns>
    public static void AddTableSetServiceClient<TBuilder>(this TBuilder builder, Uri endpoint, TokenCredential credential)
        where TBuilder : IAzureClientFactoryBuilder
    {
        builder.RegisterClientFactory<TableSetService, TableClientOptions>(options => new TableSetService(endpoint, credential, options));
    }
}
