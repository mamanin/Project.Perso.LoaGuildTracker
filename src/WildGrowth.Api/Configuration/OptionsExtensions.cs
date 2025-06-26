using WildGrowth.Options;

namespace WildGrowth.Configuration;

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
    public static void AddApplicationOptions(this IServiceCollection services, IConfiguration configuration)
    {
        services
            .AddOptions<AppConfigOptions>()
            .Bind(configuration.GetSection(AppConfigOptions.OptionsKey))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services
            .AddOptions<SettingsOptions>()
            .Bind(configuration.GetSection(SettingsOptions.OptionsKey))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services
            .AddOptions<ApplicationInsightsOptions>()
            .Bind(configuration.GetSection(ApplicationInsightsOptions.OptionsKey))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services
            .AddOptions<ClientApplicationOptions>()
            .Bind(configuration.GetSection(ClientApplicationOptions.OptionsKey))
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

        services
            .AddOptions<ServiceBusOptions>()
            .Bind(configuration.GetSection(ServiceBusOptions.OptionsKey))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services
            .AddOptions<DataProtectionOptions>()
            .Bind(configuration.GetSection(DataProtectionOptions.OptionsKey))
            .ValidateDataAnnotations()
            .ValidateOnStart();
    }
}
