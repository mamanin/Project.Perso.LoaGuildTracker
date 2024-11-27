using Microsoft.Extensions.Options;
using WildGrowth.Api.Options;

namespace WildGrowth.Api.Configuration;

/// <summary>
///     Service collection extensions for application purpose
/// </summary>
public static class OptionsExtensions
{
    /// <summary>
    /// Setups the azure services configuration to let the application running as intended.
    /// </summary>
    /// <param name="services">Service collection for registering services.</param>
    /// <param name="configuration">Configuration properties.</param>
    public static IServiceCollection AddApplicationOptions(this IServiceCollection services, IConfiguration configuration)
    {

        services
            .AddOptions<CosmosOptions>()
            .Bind(configuration.GetSection(CosmosOptions.OptionsKey))
            .ValidateDataAnnotations();
        
        services
            .AddOptions<Adb2cAuthenticationOptions>()
            .Bind(configuration.GetSection(Adb2cAuthenticationOptions.OptionsKey))
            .ValidateDataAnnotations();
        
        return services;
    }
}