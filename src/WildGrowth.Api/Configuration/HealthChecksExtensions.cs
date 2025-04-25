using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using WildGrowth.Persistence;

namespace WildGrowth.Configuration;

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
    public static void AddApplicationHealthChecks(this IServiceCollection services)
    {
        services
            .AddHealthChecks()
            .AddCheck(
                HealthCheckSelfName,
                () => HealthCheckResult.Healthy()
            )
            .AddDbContextCheck(
                failureStatus: HealthStatus.Unhealthy,
                tags: TagsDbContext,
                customTestQuery: PerformCosmosHealthCheck()
            );
    }

    /// <summary>
    ///     Use health checks endpoints to set up application states :
    ///     - healtz/startup : Determine if the application has started
    ///     - healtz/readiness : Determine if the application is ready to receive requests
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
    }

    /// <summary>
    ///     Perform a health check on the Cosmos DB client.
    /// </summary>
    /// <returns></returns>
    private static Func<ApplicationContext, CancellationToken, Task<bool>> PerformCosmosHealthCheck()
        => async (context, _) =>
        {
            try
            {
                await context.Database.GetCosmosClient().ReadAccountAsync().ConfigureAwait(false);
            }
            catch (HttpRequestException)
            {
                return false;
            }

            return true;
        };
}
