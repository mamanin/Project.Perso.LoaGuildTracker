using Azure.Identity;
using Microsoft.AspNetCore.DataProtection;
using WildGrowth.Extensions;

namespace WildGrowth.Configuration;

/// <summary>
///     Web application builder extensions for application purpose.
/// </summary>
public static class WebApplicationBuilderExtensions
{
    /// <summary>
    ///     Set up the services to let the application running as intended.
    /// </summary>
    /// <param name="builder">Web application builder.</param>
    public static void ConfigureApplication(this WebApplicationBuilder builder)
    {
        // Add console output to support default logging solution at container level
        builder.Logging.AddConsole();

        // Create an Azure default identity
        var credentials = new DefaultAzureCredential();

        // TODO: USE KEY NAMES

        // Add Azure App Configuration
        builder.Configuration.AddAzureAppConfiguration(options => options
            .Connect(builder.Configuration.GetRequiredUri("AppConfig:Endpoint"), credentials)
            .ConfigureRefresh(ro => ro.Register("Settings:Sentinel", true))
            .ConfigureKeyVault(kv => kv.SetCredential(credentials))
        );

        // Add Data Protection in production
        if (builder.Environment.IsProduction())
        {
            builder
                .Services
                .AddDataProtection()
                .PersistKeysToAzureBlobStorage(builder.Configuration.GetRequiredUri("DataProtection:BlobStorageUri"), credentials)
                .ProtectKeysWithAzureKeyVault(builder.Configuration.GetRequiredUri("DataProtection:KeyVaultKeyUri"), credentials);
        }

        // Add options
        builder.Services.AddApplicationOptions(builder.Configuration);

        // Add monitoring through OpenTelemetry
        builder.AddOpenTelemetry(builder.Configuration);

        // Add all application specific services
        builder.Services.AddApplicationServices(builder.Environment, builder.Configuration, credentials);

        // Add all handling buses
        builder.Services.AddHandlingBuses(builder.Host, builder.Environment, builder.Configuration, credentials);

        // Add ProblemDetails format error : https://learn.microsoft.com/fr-fr/aspnet/core/fundamentals/minimal-apis/handle-errrors#problem-details
        builder.Services.AddProblemDetails();
        builder.Services.AddExceptionHandler<ExceptionHandlerExtension>();
    }
}
