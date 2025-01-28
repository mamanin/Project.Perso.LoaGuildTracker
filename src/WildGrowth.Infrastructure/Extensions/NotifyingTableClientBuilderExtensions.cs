using Azure.Core.Extensions;
using Azure.Data.Tables;
using WildGrowth.Infrastructure.Repositories.Tables.Clients;

namespace WildGrowth.Infrastructure.Extensions;

/// <summary>
///     Extension methods to add <see cref="NotifyingTableServiceClient"/> to the <see cref="IAzureClientBuilder{TClient, TOptions}"/>.
/// </summary>
public static class TableClientBuilderExtensions
{
    /// <summary>
    ///     Adds a <see cref="NotifyingTableServiceClient"/> to the <see cref="IAzureClientBuilder{TClient, TOptions}"/>.
    /// </summary>
    /// <param name="builder"></param>
    /// <param name="connectionString"></param>
    /// <typeparam name="TBuilder"></typeparam>
    /// <returns></returns>
    public static IAzureClientBuilder<NotifyingTableServiceClient, TableClientOptions> AddNotifyingTableServiceClient<TBuilder>(this TBuilder builder, string connectionString)
        where TBuilder : IAzureClientFactoryBuilder
        => builder.RegisterClientFactory<NotifyingTableServiceClient, TableClientOptions>(options => new NotifyingTableServiceClient(connectionString, options));
}
