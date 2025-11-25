using Aspire.Hosting.JavaScript;
using Microsoft.Extensions.Configuration;

namespace WildGrowth.Configurations;

/// <summary>
///     Extensions for configuring the Client resource.
/// </summary>
public static class ClientConfiguration
{
    /// <summary>
    ///     The configuration key for the Client resource.
    /// </summary>
    private const string ClientConfigurationKey = "Client";

    /// <summary>
    ///     Configures default environment variables for the Client resource.
    /// </summary>
    /// <param name="builder"></param>
    /// <param name="configuration"></param>
    /// <returns></returns>
    public static IResourceBuilder<ViteAppResource> ConfigureDefaultEnvironment(this IResourceBuilder<ViteAppResource> builder, IConfiguration configuration)
        => builder
            .WithEnvironment("VITE_AUTH_CLIENT_ID", configuration[$"{ClientConfigurationKey}:Auth:ClientId"])
            .WithEnvironment("VITE_AUTH_DOMAIN", configuration[$"{ClientConfigurationKey}:Auth:Domain"])
            .WithEnvironment("VITE_AUTH_AUTHORITY", configuration[$"{ClientConfigurationKey}:Auth:Authority"])
            .WithEnvironment("VITE_AUTH_DISCORD_POLICY", configuration[$"{ClientConfigurationKey}:Auth:DiscordPolicy"])
            .WithEnvironment("VITE_AUTH_BASE_SCOPE_URL", configuration[$"{ClientConfigurationKey}:Auth:BaseScopeUrl"]);
}
