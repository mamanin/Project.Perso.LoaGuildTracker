using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.ServiceDiscovery;

namespace WildGrowth;

/// <summary>
///     Adds default Aspire services to the host builder.
/// </summary>
/// <remarks>
///     This project should be referenced by each service project in your solution.
///     To learn more about using this project, see <see href="https://aka.ms/dotnet/aspire/service-defaults"/>
/// </remarks>
public static class AspireExtensions
{
    /// <summary>
    ///     Adds default Aspire services to the host builder.
    /// </summary>
    /// <param name="builder"></param>
    /// <typeparam name="TBuilder"></typeparam>
    public static void AddAspireServiceDefaults<TBuilder>(this TBuilder builder) where TBuilder : IHostApplicationBuilder
    {
        builder.Services.AddServiceDiscovery();

        builder.Services.ConfigureHttpClientDefaults(http =>
        {
            http.AddStandardResilienceHandler();
            http.AddServiceDiscovery();
        });

        builder.Services.Configure<ServiceDiscoveryOptions>(options =>
        {
            options.AllowedSchemes = ["https"];
        });
    }
}
