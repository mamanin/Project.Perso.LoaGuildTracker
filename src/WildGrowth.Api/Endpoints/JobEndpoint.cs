using Microsoft.AspNetCore.Mvc;
using WildGrowth.Endpoints.Abstractions;

namespace WildGrowth.Endpoints;

public class JobEndpoint : IEndpoint
{
    public static void Register(IEndpointRouteBuilder endpoints)
    {
        var jobs = endpoints
            .MapGroup("jobs");

        jobs
            .MapPost(
                "/cron",
                async (
                    [FromHeader(Name = "Loawdg-Dapr-Api-Key")] string apiKey,
                    ILogger<JobEndpoint> logger,
                    CancellationToken cancellationToken = default
                ) =>
                {
                    logger.LogInformation("Job trigger started.");
                    
                    logger.LogInformation("Dapr key : {0}.", apiKey);
                    logger.LogInformation("Dapr key : {0}.", apiKey);
                    logger.LogInformation("Dapr key : {0}.", apiKey);
                    logger.LogInformation("Dapr key : {0}.", apiKey);
                    logger.LogInformation("Dapr key : {0}.", apiKey);
                    
                    await Task.Delay(1000, cancellationToken);
                    
                    logger.LogInformation("Job trigger ended.");

                    return Results.Ok("Job triggered successfully.");
                })
            .Produces(StatusCodes.Status200OK)
            .WithName("CronJob");

        jobs
            .MapPost(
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
            .WithName("QueueJob");
    }
}
