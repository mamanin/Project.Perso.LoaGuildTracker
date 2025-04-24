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
    /// <returns></returns>
    public static void ConfigureApplication(this WebApplicationBuilder builder)
    {
        // Add console output to support default logging solution at container level
        builder.Logging.AddConsole();

        // Create an Azure default identity
        var credentials = new DefaultAzureCredential();

        // Add Azure App Configuration
        builder.Configuration.AddAzureAppConfiguration(
            options => options
                .Connect(builder.Configuration.GetRequiredString("AppConfig:Endpoint").GetRequiredUri(), credentials)
                .ConfigureRefresh(ro => ro.Register("Settings:Sentinel", refreshAll: true))
                .ConfigureKeyVault(kv => kv.SetCredential(credentials))
        );
        
        // Add Data Protection
        builder.Services.AddDataProtection()
            .PersistKeysToAzureBlobStorage(
                builder.Configuration.GetRequiredString("DataProtection:BlobStorageUri").GetRequiredUri(),
                credentials
            )
            .ProtectKeysWithAzureKeyVault(
                builder.Configuration.GetRequiredString("DataProtection:KeyVaultKeyUri").GetRequiredUri(),
                credentials
            );
        
        // Add options
        builder.Services.AddApplicationOptions(builder.Configuration);

        // Add monitoring through OpenTelemetry
        builder.AddOpenTelemetry(builder.Configuration);

        // Add all application specific services
        builder.Services.AddApplicationServices(builder.Configuration, credentials);

        // Add ProblemDetails format error : https://learn.microsoft.com/fr-fr/aspnet/core/fundamentals/minimal-apis/handle-errrors#problem-details
        builder.Services.AddProblemDetails();
        builder.Services.AddExceptionHandler<ExceptionHandlerExtension>();
    }
}
