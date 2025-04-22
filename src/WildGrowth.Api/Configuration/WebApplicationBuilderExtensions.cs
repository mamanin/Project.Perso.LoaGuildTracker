using Azure.Identity;
using Microsoft.Extensions.Configuration.AzureAppConfiguration;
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
        DefaultAzureCredential credentials = new();
        
        // Add Azure App Configuration
        builder.Configuration.AddAzureAppConfiguration(options =>
            options
                .Connect(builder.Configuration.GetRequiredString("AppConfig:Endpoint").GetRequiredUri(), credentials)
                .Select(KeyFilter.Any, "Api")
                .ConfigureKeyVault(kv => kv.SetCredential(credentials))
                .ConfigureRefresh(ro => ro.Register("Api:Settings:Sentinel", refreshAll: true))
        );
        
        // Add options
        builder.Services.AddApplicationOptions(builder.Configuration);

        // Add monitoring through OpenTelemetry
        builder.AddOpenTelemetry(builder.Configuration);

        // Add all application specific services
        builder.Services.AddApplicationServices(builder.Configuration, credentials);

        // Add ProblemDetails format error : https://learn.microsoft.com/fr-fr/aspnet/core/fundamentals/minimal-apis/handle-errrors?view=aspnetcore-7.0#problem-details
        builder.Services.AddProblemDetails();
        builder.Services.AddExceptionHandler<ExceptionHandlerExtension>();
    }
}
