using Microsoft.Extensions.Azure;
using OpenTelemetry;
using Scalar.AspNetCore;
using WildGrowth.Configuration.Extensions;

namespace WildGrowth.Configuration;

/// <summary>
///     Local tool extensions for development purpose.
/// </summary>
public static class LocalToolExtensions
{
    /// <summary>
    ///     The configuration key prefix to load local development settings.
    /// </summary>
    private const string ScalarConfigurationKey = "Scalar";

    /// <summary>
    ///     The configuration key prefix to load connection strings from Aspire settings.
    /// </summary>
    private const string ConnectionStringsKey = "ConnectionStrings";

    /// <summary>
    ///     The configuration key for the OTLP endpoint from Aspire settings.
    /// </summary>
    private const string OtlpEndpointKey = "OTEL_EXPORTER_OTLP_ENDPOINT";

    /// <summary>
    ///     Configure the local development tools.
    /// </summary>
    /// <param name="app"></param>
    /// <param name="configuration"></param>
    public static void AddLocalConfiguration(
        this IEndpointRouteBuilder app,
        IConfiguration configuration)
    {
        // Add OpenAPI and Scalar API Reference
        app.MapOpenApi();
        app.MapScalarApiReference(options =>
        {
            options.WithTheme(ScalarTheme.Purple);
            options
                .AddPreferredSecuritySchemes(Microsoft.Identity.Web.Constants.Bearer)
                .AddAuthorizationCodeFlow(
                    Microsoft.Identity.Web.Constants.Bearer,
                    flow => flow
                        .WithClientId(configuration.GetRequiredString($"{ScalarConfigurationKey}:ClientId"))
                        .WithPkce(Pkce.Sha256)
                        .WithAuthorizationUrl(configuration.GetRequiredString($"{ScalarConfigurationKey}:AuthorizationUrl"))
                        .WithTokenUrl(configuration.GetRequiredString($"{ScalarConfigurationKey}:TokenUrl"))
                        .WithSelectedScopes(configuration.GetRequiredString($"{ScalarConfigurationKey}:Scopes"))
                );
        });
    }

    /// <summary>
    ///     Adds a local Service Bus client for development purpose.
    /// </summary>
    /// <param name="builder"></param>
    /// <param name="configuration"></param>
    public static void AddLocalServiceBusClient(
        this AzureClientFactoryBuilder builder,
        IConfiguration configuration)
        => builder.AddServiceBusClient(configuration.GetRequiredString($"{ConnectionStringsKey}:wdglocalsbn"));

    /// <summary>
    ///     Adds a local OTLP exporter for development purpose.
    /// </summary>
    /// <param name="services"></param>
    /// <param name="configuration"></param>
    public static void AddLocalOptlExporter(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        configuration.GetRequiredUri(OtlpEndpointKey);
        services.AddOpenTelemetry().UseOtlpExporter();
    }
}
