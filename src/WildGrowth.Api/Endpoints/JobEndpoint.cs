using WildGrowth.Endpoints.Abstractions;

namespace WildGrowth.Endpoints;

public class JobEndpoint : IEndpoint
{
    public static void Register(IEndpointRouteBuilder endpoints)
    {
        var jobs = endpoints
            .MapGroup("jobs");

        jobs
            .MapGet(
                "/trigger",
                async (
                    ILogger<JobEndpoint> logger,
                    CancellationToken cancellationToken = default
                ) =>
                {
                    logger.LogInformation("Job trigger started.");
                    
                    await Task.Delay(1000, cancellationToken);
                    
                    logger.LogInformation("Job trigger ended.");

                    return Results.Ok("Job triggered successfully.");
                })
            .Produces(StatusCodes.Status200OK)
            .WithName("JobTrigger");

        jobs
            .MapGet(
                "/queue",
                async (
                    ILogger<JobEndpoint> logger,
                    CancellationToken cancellationToken = default
                ) =>
                {
                    logger.LogInformation("Job queue started.");
                    
                    await Task.Delay(1000, cancellationToken);
                    
                    logger.LogInformation("Job queue ended.");

                    return Results.Ok("Job queue processed successfully.");
                })
            .Produces(StatusCodes.Status200OK)
            .WithName("JobQueue");
    }
}
