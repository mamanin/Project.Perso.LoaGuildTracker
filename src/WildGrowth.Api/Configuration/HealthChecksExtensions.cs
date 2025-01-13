using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using WildGrowth.Infrastructure.Persistence;

namespace WildGrowth.Api.Configuration;

/// <summary>
///     Various health checks extensions.
/// </summary>
public static class HealthChecksExtensions
{
    private const string ServicesName = "services";
    private const string HealthCheckName = "healthz";
    private const string HealthCheckSelfName = "self";
    private const string HealthCheckStartupName = "startup";
    private const string HealthCheckReadinessName = "readiness";
    private const string HealthCheckLivenessName = "liveness";

    private static readonly string[] TagsDbContext = [ServicesName];

    /// <summary>
    ///     Add health checks services corresponding to the application dependancies.
    /// </summary>
    /// <param name="services"></param>
    /// <returns></returns>
    public static IServiceCollection AddApplicationHealthChecks(this IServiceCollection services)
    {
        services
            .AddHealthChecks()
            .AddCheck(
                HealthCheckSelfName,
                () => HealthCheckResult.Healthy()
            )
            .AddDbContextCheck<ApplicationContext>(
                failureStatus: HealthStatus.Unhealthy,
                tags: TagsDbContext
            );

        return services;
    }

    /// <summary>
    ///     Use health checks endpoints to set up application states :
    ///     - healtz/startup : Determine if the application has started
    ///     - healtz/readiness : Determine if the application is ready to receive requests
    ///     - healtz/liveness : Determine if the application is up and running
    /// </summary>
    /// <param name="applicationBuilder"></param>
    /// <returns></returns>
    public static IApplicationBuilder UseHealthChecks(this IApplicationBuilder applicationBuilder)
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
                        HealthCheckReadinessName,
                        new HealthCheckOptions
                        {
                            ResultStatusCodes = resultStatusCodes,
                            Predicate = r => r.Tags.Contains(ServicesName)
                        }
                    )
                    .AllowAnonymous();

                healthCheckGroup
                    .MapHealthChecks(
                        HealthCheckLivenessName,
                        new HealthCheckOptions
                        {
                            ResultStatusCodes = resultStatusCodes,
                            Predicate = r => r.Tags.Contains(ServicesName)
                        }
                    )
                    .AllowAnonymous();
            }
        );
        return applicationBuilder;
    }
}
