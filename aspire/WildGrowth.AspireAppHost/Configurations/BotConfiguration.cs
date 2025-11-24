using Microsoft.Extensions.Configuration;

namespace WildGrowth.Configurations;

/// <summary>
///     Extensions for configuring the Bot container.
/// </summary>
public static class BotConfiguration
{
    /// <summary>
    ///     The configuration key for the Bot container.
    /// </summary>
    private const string BotConfigurationKey = "Bot";

    /// <summary>
    ///     Configures default environment variables for the Bot container.
    /// </summary>
    /// <param name="builder"></param>
    /// <param name="configuration"></param>
    /// <returns></returns>
    public static IResourceBuilder<GolangAppExecutableResource> ConfigureDefaultEnvironment(
        this IResourceBuilder<GolangAppExecutableResource> builder,
        IConfiguration configuration)
        => builder
            .WithEnvironment("Environment", "Aspire")
            .WithEnvironment("AZURE_TENANT_ID", configuration["Azure:TenantId"])
            .WithEnvironment("AZURE_CLIENT_ID", configuration["Azure:ClientId"])
            .WithEnvironment("OTEL_ENABLED", "false") // TODO: enable OTEL for Aspire
            .WithEnvironment("OTEL_EXPORTER_OTLP_ENDPOINT", "host.docker.internal:19099")
            .WithEnvironment("AZURE_APP_CONFIG_ENDPOINT", configuration[$"{BotConfigurationKey}:AppConfigEndpoint"])
            .WithEnvironment("DISCORD_PREFIX", configuration[$"{BotConfigurationKey}:Discord:Prefix"]);
}
