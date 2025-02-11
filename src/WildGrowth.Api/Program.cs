using WildGrowth.Configuration;
using WildGrowth.Configuration.Constants;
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
    .MapGroup(RoutesSegments.GroupPath)
    .MapAllEndpoints();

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
