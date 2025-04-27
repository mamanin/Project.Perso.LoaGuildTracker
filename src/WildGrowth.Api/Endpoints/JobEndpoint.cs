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

                    if (apiKey.Equals("my-test-api-key", StringComparison.InvariantCultureIgnoreCase))
                    {
                        logger.LogInformation($"Good Dapr key : {apiKey}.");
                        logger.LogInformation($"Good Dapr key : {apiKey}.");
                        logger.LogInformation($"Good Dapr key : {apiKey}.");
                        logger.LogInformation($"Good Dapr key : {apiKey}.");
                        logger.LogInformation($"Good Dapr key : {apiKey}.");
                        logger.LogInformation($"Good Dapr key : {apiKey}.");
                        logger.LogInformation($"Good Dapr key : {apiKey}.");
                    }
                    else
                    {
                        logger.LogInformation($"Wrong Dapr key : {apiKey}.");
                        logger.LogInformation($"Wrong Dapr key : {apiKey}.");
                        logger.LogInformation($"Wrong Dapr key : {apiKey}.");
                        logger.LogInformation($"Wrong Dapr key : {apiKey}.");
                    }
                    
                    await Task.Delay(1000, cancellationToken);
                    
                    logger.LogInformation("Job trigger ended.");

                    return Results.Ok(apiKey);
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
