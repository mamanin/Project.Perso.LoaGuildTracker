using WildGrowth.Configurations;

var builder = DistributedApplication.CreateBuilder(args);

// Add Secrets
var azClientSecret = builder
    .AddParameter("azure-client-secret", secret: true);

// Add Service Bus
var serviceBus = builder
    .AddAzureServiceBus("wdglocalsbn")
    .RunAsEmulator(c => c.WithLifetime(ContainerLifetime.Persistent));

serviceBus.AddServiceBusQueue("characters-tracker-reset");
serviceBus.AddServiceBusQueue("event-notify");
serviceBus.AddServiceBusQueue("event-command");
serviceBus.AddServiceBusQueue("event-manager");

// Configure Apps
var api = builder
    .AddProject<Projects.WildGrowth_Api>("wildgrowth-api")
    .WithReference(serviceBus)
    .WaitFor(serviceBus)
    .ConfigureDefaultEnvironment(builder.Configuration)
    .WithHttpHealthCheck("/healthz/startup")
    .WithHttpHealthCheck("/healthz/liveness")
    .WithExternalHttpEndpoints();

// TODO: use CommunityToolkit for Go
_ = builder
    .AddDockerfile("wildgrowth-bot", "../../src/WildGrowth.Bot")
    .WithReference(serviceBus)
    .WaitFor(serviceBus)
    .WithOtlpExporter(OtlpProtocol.Grpc)
    .WithEnvironment("AZURE_CLIENT_SECRET", azClientSecret)
    .ConfigureDefaultEnvironment(builder.Configuration);

_ = builder
    .AddViteApp("wildgrowth-client", "../../src/WildGrowth.Client/wildgrowth-client")
    .WithReference(api)
    .WaitFor(api)
    .WithEnvironment("VITE_API_URL", $"{api.GetEndpoint("https")}/api")
    .ConfigureDefaultEnvironment(builder.Configuration)
    .WithEndpoint("http", e => e.Port = 5173);

builder
    .Build()
    .Run();
