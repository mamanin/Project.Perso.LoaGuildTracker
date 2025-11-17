using Microsoft.Extensions.Configuration;

namespace WildGrowth.Configurations;

/// <summary>
///     Extensions for configuring the Api resource.
/// </summary>
public static class ApiConfiguration
{
    /// <summary>
    ///     The configuration key for the Api resource.
    /// </summary>
    private const string ApiConfigurationKey = "Api";

    /// <summary>
    ///     Configures default environment variables for the Api resource.
    /// </summary>
    /// <param name="builder"></param>
    /// <param name="configuration"></param>
    /// <returns></returns>
    public static IResourceBuilder<ProjectResource> ConfigureDefaultEnvironment(this IResourceBuilder<ProjectResource> builder, IConfiguration configuration)
        => builder
            .WithEnvironment("ASPNETCORE_ENVIRONMENT", "Aspire")
            .WithEnvironment("AZURE_TENANT_ID", configuration["Azure:TenantId"])
            .WithEnvironment("AppConfig:Endpoint", configuration[$"{ApiConfigurationKey}:AppConfigEndpoint"])
            .WithEnvironment("Scalar:ClientId", configuration[$"{ApiConfigurationKey}:Scalar:ClientId"])
            .WithEnvironment("Scalar:AuthorizationUrl", configuration[$"{ApiConfigurationKey}:Scalar:AuthorizationUrl"])
            .WithEnvironment("Scalar:TokenUrl", configuration[$"{ApiConfigurationKey}:Scalar:TokenUrl"])
            .WithEnvironment("Scalar:Scopes", configuration[$"{ApiConfigurationKey}:Scalar:Scopes"]);
}
