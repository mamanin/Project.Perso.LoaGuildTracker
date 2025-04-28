using Microsoft.AspNetCore.Mvc;
using WildGrowth.Configuration;
using WildGrowth.Endpoints.Abstractions;
using WildGrowth.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Create startup logger
using var loggerBuilder = LoggerFactory.Create(loggingBuilder => loggingBuilder.AddConsole());
var logger = loggerBuilder.CreateLogger("Startup");
logger.InfoApplicationStarting();

// Configure application services
builder.ConfigureApplication();

var app = builder.Build();
logger.InfoApplicationConfigurationDone();

// Map all endpoints 
app
    .MapGroup("api")
    .MapAllEndpoints();

// Add direct Dapr endpoint for testing
app.MapPost("/reset-tracker-trigger", async ([FromHeader(Name = "Loawdg-Dapr-Api-Key")] string apiKey, ILogger<Program> plogger, CancellationToken cancellationToken) => {
    plogger.LogInformation("Direct cron endpoint triggered!");

    if (string.IsNullOrWhiteSpace(apiKey))
    {
        plogger.LogInformation("Header Loawdg-Dapr-Api-Key is empty!");
    }
    else
    {
        plogger.LogInformation($"Header Loawdg-Dapr-Api-Key : {apiKey} !");
        plogger.LogInformation($"Header Loawdg-Dapr-Api-Key : {apiKey} !");
        plogger.LogInformation($"Header Loawdg-Dapr-Api-Key : {apiKey} !");
        plogger.LogInformation($"Header Loawdg-Dapr-Api-Key : {apiKey} !");
    }
    
    plogger.LogInformation("Direct cron endpoint ended!");
    
    await Task.Delay(100, cancellationToken);
    return Results.Ok("Direct cron endpoint success");
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.ConfigureMiddlewares();

app.MapFallback(() => ProblemDetailsResultsExtension.NotFound("Bad route"));

// Run the application
logger.InfoApplicationReady();
app.Run();
