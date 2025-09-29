using Azure.Identity;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Configuration.AzureAppConfiguration;
using WildGrowth.Extensions;
using WildGrowth.Options;
using DataProtectionOptions = WildGrowth.Options.DataProtectionOptions;

namespace WildGrowth.Configuration;

/// <summary>
///     Web application builder extensions for application purpose.
/// </summary>
public static class WebApplicationBuilderExtensions
{
    /// <summary>
    ///     The configuration key prefix to load from Azure App Configuration.
    /// </summary>
    private const string ConfigurationKey = "Api";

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

        // Add Azure App Configuration
        builder.Configuration.AddAzureAppConfiguration(options => options
            .Connect(builder.Configuration.GetRequiredUri($"{AppConfigOptions.OptionsKey}:{nameof(AppConfigOptions.Endpoint)}"), credentials)
            .ConfigureRefresh(ro => ro.Register($"{ConfigurationKey}:{SettingsOptions.OptionsKey}:{nameof(SettingsOptions.Sentinel)}", true))
            .Select(KeyFilter.Any, $"{ConfigurationKey}:")
            .TrimKeyPrefix($"{ConfigurationKey}:")
            .ConfigureKeyVault(kv => kv.SetCredential(credentials))
        );

        // Add Data Protection in production
        if (builder.Environment.IsProduction())
        {
            builder
                .Services
                .AddDataProtection()
                .PersistKeysToAzureBlobStorage(
                    builder.Configuration.GetRequiredUri($"{DataProtectionOptions.OptionsKey}:{nameof(DataProtectionOptions.BlobStorageUri)}"),
                    credentials)
                .ProtectKeysWithAzureKeyVault(
                    builder.Configuration.GetRequiredUri($"{DataProtectionOptions.OptionsKey}:{nameof(DataProtectionOptions.KeyVaultKeyUri)}"),
                    credentials);
        }

        // Add options
        builder.Services.AddApplicationOptions(builder.Configuration);

        // Add monitoring through OpenTelemetry
        builder.AddOpenTelemetry(builder.Configuration);

        // Add all application specific services
        builder.Services.AddApplicationServices(builder.Environment, builder.Configuration, credentials);

        // Add ProblemDetails format error : https://learn.microsoft.com/fr-fr/aspnet/core/fundamentals/minimal-apis/handle-errrors#problem-details
        builder.Services.AddProblemDetails();
        builder.Services.AddExceptionHandler<ExceptionHandlerExtension>();
    }
}
