using Scalar.AspNetCore;

namespace WildGrowth.Configuration;

/// <summary>
///     Local tool extensions for development purpose.
/// </summary>
public static class LocalToolExtensions
{
    /// <summary>
    ///     The configuration key prefix to load local development settings.
    /// </summary>
    private const string LocalConfigurationKey = "LocalDevelopment";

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
                        .WithClientId(configuration.GetRequiredString($"{LocalConfigurationKey}:ClientId"))
                        .WithPkce(Pkce.Sha256)
                        .WithAuthorizationUrl(configuration.GetRequiredString($"{LocalConfigurationKey}:AuthorizationUrl"))
                        .WithTokenUrl(configuration.GetRequiredString($"{LocalConfigurationKey}:TokenUrl"))
                        .WithSelectedScopes(configuration.GetRequiredString($"{LocalConfigurationKey}:Scopes"))
                );
        });
    }
}
