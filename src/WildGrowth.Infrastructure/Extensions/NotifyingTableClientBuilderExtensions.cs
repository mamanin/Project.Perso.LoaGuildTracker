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
    /// <param name="connectionString"></param>
    /// <typeparam name="TBuilder"></typeparam>
    /// <returns></returns>
    public static void AddNotifyingTableServiceClient<TBuilder>(this TBuilder builder, string connectionString)
        where TBuilder : IAzureClientFactoryBuilder
    {
        builder.RegisterClientFactory<TableSetService, TableClientOptions>(options => new TableSetService(connectionString, options));
    }
}
