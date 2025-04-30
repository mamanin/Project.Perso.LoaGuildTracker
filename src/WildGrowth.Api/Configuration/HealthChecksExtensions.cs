using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace WildGrowth.Configuration;

/// <summary>
///     Various health checks extensions.
/// </summary>
public static class HealthChecksExtensions
{
    // Group name for health checks
    private const string HealthCheckName = "healthz";
    
    // Tags for health checks
    private const string HealthCheckStartupName = "startup";
    private const string HealthCheckLivenessName = "liveness";
    
    // Self name for health checks
    private const string HealthCheckSelfName = "self";

    /// <summary>
    ///     Add health checks services corresponding to the application dependancies.
    /// </summary>
    /// <param name="services"></param>
    /// <returns></returns>
    public static void AddApplicationHealthChecks(this IServiceCollection services)
    {
        services
            .AddHealthChecks()
            .AddCheck(
                HealthCheckSelfName,
                () => HealthCheckResult.Healthy(),
                tags: [HealthCheckStartupName, HealthCheckLivenessName]
            );
    }

    /// <summary>
    ///     Use health checks endpoints to set up application states :
    ///     - healtz/startup : Determine if the application has started
    ///     - healtz/liveness : Determine if the application is up and running
    /// </summary>
    /// <param name="applicationBuilder"></param>
    /// <returns></returns>
    public static void UseHealthChecks(this IApplicationBuilder applicationBuilder)
    {
        var resultStatusCodes = new Dictionary<HealthStatus, int>
        {
            [HealthStatus.Healthy] = StatusCodes.Status200OK,
            [HealthStatus.Degraded] = StatusCodes.Status200OK,
            [HealthStatus.Unhealthy] = StatusCodes.Status503ServiceUnavailable
        };

        applicationBuilder.UseEndpoints(
            endpoints =>
            {
                var healthCheckGroup = endpoints
                    .MapGroup(HealthCheckName)
                    .AllowAnonymous();

                healthCheckGroup
                    .MapHealthChecks(
                        HealthCheckStartupName,
                        new HealthCheckOptions
                        {
                            ResultStatusCodes =
                            {
                                [HealthStatus.Healthy] = StatusCodes.Status200OK,
                                [HealthStatus.Degraded] = StatusCodes.Status503ServiceUnavailable,
                                [HealthStatus.Unhealthy] = StatusCodes.Status503ServiceUnavailable
                            },
                            Predicate = r => r.Tags.Contains(HealthCheckSelfName)
                        }
                    )
                    .AllowAnonymous();

                healthCheckGroup
                    .MapHealthChecks(
                        HealthCheckLivenessName,
                        new HealthCheckOptions
                        {
                            ResultStatusCodes = resultStatusCodes,
                            Predicate = r => r.Tags.Contains(HealthCheckLivenessName)
                        }
                    )
                    .AllowAnonymous();
            }
        );
    }
}
