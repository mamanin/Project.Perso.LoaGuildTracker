using WildGrowth.Infrastructure.Options;

namespace WildGrowth.Api.Configuration;

/// <summary>
///     Service collection extensions for application purpose.
/// </summary>
public static class OptionsExtensions
{
    /// <summary>
    ///     Setups the azure services configuration to let the application running as intended.
    /// </summary>
    /// <param name="services">Service collection for registering services.</param>
    /// <param name="configuration">Configuration properties.</param>
    public static IServiceCollection AddApplicationOptions(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddOptions<ApplicationOptions>()
            .Bind(configuration.GetSection(ApplicationOptions.OptionsKey))
            .ValidateDataAnnotations()
            .ValidateOnStart();
        
        services
            .AddOptions<AzureOptions>()
            .Bind(configuration.GetSection(AzureOptions.OptionsKey))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services
            .AddOptions<CosmosOptions>()
            .Bind(configuration.GetSection(CosmosOptions.OptionsKey))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services
            .AddOptions<Adb2cOptions>()
            .Bind(configuration.GetSection(Adb2cOptions.OptionsKey))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services
            .AddOptions<TableStorageOptions>()
            .Bind(configuration.GetSection(TableStorageOptions.OptionsKey))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services
            .AddOptions<WebPubSubOptions>()
            .Bind(configuration.GetSection(WebPubSubOptions.OptionsKey))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        return services;
    }
}
