using WildGrowth.Configuration;
using WildGrowth.Endpoints.Abstractions;
using WildGrowth.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Create startup logger
using var loggerBuilder = LoggerFactory.Create(loggingBuilder => loggingBuilder.AddConsole());

var logger = loggerBuilder.CreateLogger("Startup");
logger.InfoApplicationStarting(DateTime.Now);

// Configure application services
builder.ConfigureApplication();

var app = builder.Build();
logger.InfoApplicationConfigurationDone(DateTime.Now);

// Map all endpoints 
app
    .MapGroup("api")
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
logger.InfoApplicationReady(DateTime.Now);
app.Run();
