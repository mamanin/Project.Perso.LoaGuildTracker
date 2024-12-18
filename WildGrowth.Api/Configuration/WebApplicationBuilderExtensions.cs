using Azure.Identity;
using WildGrowth.Api.Extensions;
using WildGrowth.Infrastructure.Options;

namespace WildGrowth.Api.Configuration;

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
    public static WebApplicationBuilder ConfigureApplication(this WebApplicationBuilder builder)
    {
        // Create an Azure default identity
        var credentialOptions = new DefaultAzureCredentialOptions
        {
            TenantId = builder.Configuration
                .GetSection(ApplicationOptions.OptionsKey)
                .Get<ApplicationOptions>()!
                .TenantId
        };
        var credentials = new DefaultAzureCredential(credentialOptions);
        
        // Add console output to support default logging solution at container level
        builder.Logging.AddConsole();

        // Add options
        builder.Services.AddApplicationOptions(builder.Configuration);

        // TODO: Uncomment the following line to add logging through Application Insights
        // // Add monitoring through OpenTelemetry
        // builder.AddOpenTelemetry(builder.Configuration);

        // Add all application specific services
        builder.Services.AddApplicationServices(builder.Configuration, credentials);

        // Add ProblemDetails format error : https://learn.microsoft.com/fr-fr/aspnet/core/fundamentals/minimal-apis/handle-errrors?view=aspnetcore-7.0#problem-details
        builder.Services.AddProblemDetails();
        builder.Services.AddExceptionHandler<ExceptionHandlerExtension>();

        return builder;
    }
}
