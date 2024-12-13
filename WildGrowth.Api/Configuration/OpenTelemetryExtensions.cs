using Azure.Monitor.OpenTelemetry.Exporter;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace WildGrowth.Api.Configuration;

/// <summary>
///     OpenTelemetry extensions for application purpose.
/// </summary>
public static class OpenTelemetryExtensions
{
    /// <summary>
    ///     Configures logging, distributed tracing, and metrics
    ///     <list type="bullet">
    ///         <item><term>Distributed tracing</term> uses the OTLP Exporter, which can be viewed with Jaeger</item>
    ///         <item><term>Metrics</term> uses the Prometheus Exporter</item>
    ///         <item>
    ///             <term>Logging</term> can use the OTLP Exporter, but due to limited vendor support it is not enabled by
    ///             default
    ///         </item>
    ///     </list>
    /// </summary>
    /// <param name="builder"></param>
    /// <param name="configuration"></param>
    /// <returns></returns>
    public static WebApplicationBuilder AddOpenTelemetry(
        this WebApplicationBuilder builder,
        IConfiguration configuration
    )
    {
        var resourceBuilder = ResourceBuilder
            .CreateDefault()
            .AddService(builder.Environment.ApplicationName);

        // TODO : Add the application insights connection string to the configuration
        var applicationInsightsConnectionString =
            configuration.GetRequiredString("ConfigurationKeys.ApplicationInsightsConnectionString");

        builder
            .Logging
            .AddOpenTelemetry(
                c =>
                {
                    c.SetResourceBuilder(resourceBuilder);
                    c.AddAzureMonitorLogExporter(
                        config => config.ConnectionString = applicationInsightsConnectionString);
                }
            );

        builder
            .Services
            .AddOpenTelemetry()
            .WithMetrics(
                c =>
                {
                    c.SetResourceBuilder(resourceBuilder);
                    c.AddAspNetCoreInstrumentation();
                    c.AddRuntimeInstrumentation();
                    c.AddHttpClientInstrumentation();
                    c.AddEventCountersInstrumentation(
                        options =>
                        {
                            // https://learn.microsoft.com/en-us/dotnet/core/diagnostics/available-counters
                            options.AddEventSources(
                                "Microsoft.AspNetCore.Hosting",
                                "Microsoft-AspNetCore-Server-Kestrel",
                                "System.Net.Http",
                                "System.Net.Sockets",
                                "System.Net.NameResolution",
                                "System.Net.Security"
                            );
                        }
                    );
                    c.AddAzureMonitorMetricExporter(config
                        => config.ConnectionString = applicationInsightsConnectionString);
                }
            )
            .WithTracing(
                c =>
                {
                    c.SetResourceBuilder(resourceBuilder);
                    //c.AddSource(Observability.MetricsName);
                    c.SetSampler(
                        new AlwaysOnSampler()
                    ); // We need to use AlwaysSampler to record spans from Todo.Web.Server, because there it no OpenTelemetry instrumentation
                    c.AddAspNetCoreInstrumentation();
                    c.AddHttpClientInstrumentation();
                    c.AddEntityFrameworkCoreInstrumentation();
                    c.AddAzureMonitorTraceExporter(config
                        => config.ConnectionString = applicationInsightsConnectionString);
                }
            );

        return builder;
    }
}
