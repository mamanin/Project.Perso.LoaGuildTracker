using WildGrowth;
using WildGrowth.Configuration;
using WildGrowth.Configuration.Extensions;
using WildGrowth.Endpoints.Abstractions;
using WildGrowth.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Create startup logger
using var loggerBuilder = LoggerFactory.Create(loggingBuilder => loggingBuilder.AddConsole());

var logger = loggerBuilder.CreateLogger("Startup");
logger.InfoApplicationStarting(DateTime.Now);

if (builder.Environment.IsAspire())
    builder.AddAspireServiceDefaults();

// Configure application services
builder.ConfigureApplication();

var app = builder.Build();
logger.InfoApplicationConfigurationDone(DateTime.Now);

// Map all endpoints
app
    .MapGroup("api")
    .MapAllEndpoints();

// Configure local development tools
if (app.Environment.IsLocal())
    app.AddLocalConfiguration(app.Configuration);

app.ConfigureMiddlewares();

app.MapFallback(() => ProblemDetailsResultsExtension.NotFound("Bad route"));

// Run the application
logger.InfoApplicationReady(DateTime.Now);
await app.RunAsync();
