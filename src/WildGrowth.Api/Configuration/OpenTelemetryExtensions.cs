using Azure.Monitor.OpenTelemetry.Exporter;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using WildGrowth.Options;

namespace WildGrowth.Configuration;

/// <summary>
///     OpenTelemetry extensions for application purpose.
/// </summary>
public static class OpenTelemetryExtensions
{
    /// <summary>
    ///     Configures logging, distributed tracing, and metrics.
    ///     <list type="bullet">
    ///         <item><term>Distributed tracing</term> uses the OTLP Exporter, which can be viewed with Jaeger</item>
    ///         <item><term>Metrics</term> uses the Prometheus Exporter</item>
    ///         <item>
    ///             <term>Logging</term> can use the OTLP Exporter, but due to limited vendor support it is not enabled by default.
    ///         </item>
    ///     </list>
    /// </summary>
    /// <param name="builder"></param>
    /// <param name="configuration"></param>
    /// <returns></returns>
    public static void AddOpenTelemetry(this WebApplicationBuilder builder, IConfiguration configuration)
    {
        var resourceBuilder = ResourceBuilder
            .CreateDefault()
            .AddService(builder.Environment.ApplicationName);
        
        var appInsightsOptions = configuration
            .GetRequiredSection<ApplicationInsightsOptions>();

        builder
            .Logging
            .AddOpenTelemetry(
                c =>
                {
                    c.SetResourceBuilder(resourceBuilder);
                    c.AddAzureMonitorLogExporter(
                        config => config.ConnectionString = appInsightsOptions.ConnectionString);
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
                    c.AddAzureMonitorMetricExporter(
                        config => config.ConnectionString = appInsightsOptions.ConnectionString);
                }
            )
            .WithTracing(
                c =>
                {
                    c.SetResourceBuilder(resourceBuilder);
                    c.SetSampler(new AlwaysOnSampler());
                    c.AddAspNetCoreInstrumentation();
                    c.AddHttpClientInstrumentation();
                    c.AddEntityFrameworkCoreInstrumentation();
                    c.AddAzureMonitorTraceExporter(
                        config => config.ConnectionString = appInsightsOptions.ConnectionString);
                }
            );
    }
}
