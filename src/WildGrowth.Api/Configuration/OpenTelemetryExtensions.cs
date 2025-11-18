using System.Reflection;
using Azure.Monitor.OpenTelemetry.AspNetCore;
using Azure.Monitor.OpenTelemetry.Exporter;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using WildGrowth.Configuration.Extensions;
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
    ///         <item><b>Distributed tracing</b> uses the OTLP Exporter, which can be viewed with Jaeger</item>
    ///         <item><b>Metrics</b> uses the Prometheus Exporter</item>
    ///         <item>
    ///             <b>Logging</b> can use the OTLP Exporter, but due to limited vendor support it is not enabled by
    ///             default.
    ///         </item>
    ///     </list>
    /// </summary>
    /// <param name="builder"></param>
    /// <param name="configuration"></param>
    /// <param name="targetAssembly"></param>
    public static void AddOpenTelemetry(this WebApplicationBuilder builder, IConfiguration configuration, Assembly targetAssembly)
    {
        var resourceBuilder = ResourceBuilder
            .CreateDefault()
            .AddService(
                builder.Environment.ApplicationName,
                serviceVersion: targetAssembly.GetName().Version?.ToString()
            );

        var appInsightsOptions = configuration
            .GetRequiredSection<ApplicationInsightsOptions>();

        builder
            .Logging
            .AddOpenTelemetry(c =>
                {
                    c.SetResourceBuilder(resourceBuilder);
                    c.IncludeFormattedMessage = true;
                    c.IncludeScopes = true;
                    c.AddAzureMonitorLogExporter(config => config.ConnectionString = appInsightsOptions.ConnectionString);
                }
            );

        builder
            .Services
            .AddOpenTelemetry()
            .WithMetrics(c =>
                {
                    c.SetResourceBuilder(resourceBuilder);
                    c.AddAspNetCoreInstrumentation();
                    c.AddHttpClientInstrumentation();
                    c.AddRuntimeInstrumentation();
                    c.AddEventCountersInstrumentation();
                    c.AddAzureMonitorMetricExporter(config => config.ConnectionString = appInsightsOptions.ConnectionString);
                }
            )
            .WithTracing(c =>
                {
                    c.SetResourceBuilder(resourceBuilder);
                    c.SetSampler(new AlwaysOnSampler());
                    c.AddAspNetCoreInstrumentation(t =>
                        // Exclude health check requests from tracing
                        t.Filter = context => context.Request.Path.HasValue && context.Request.Path.Value.Contains(HealthChecksExtensions.HealthCheckName)
                    );
                    c.AddHttpClientInstrumentation();
                    c.AddEntityFrameworkCoreInstrumentation();
                    c.AddAzureMonitorTraceExporter(config => config.ConnectionString = appInsightsOptions.ConnectionString);
                }
            );

        builder.ApplyConditionalRegistrations(
            builder.Environment.IsAspire(),
            b => b.Services.AddLocalOptlExporter(configuration)
        );
    }
}
