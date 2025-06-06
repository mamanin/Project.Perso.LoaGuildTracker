using Azure.Core;
using JasperFx.CodeGeneration;
using WildGrowth.Application.Models.Requests.Abstractions;
using WildGrowth.Core.Mediator.Abstractions;
using WildGrowth.Core.Mediator.Busses;
using WildGrowth.Core.Mediator.Extensions;
using WildGrowth.Infrastructure.Middlewares;
using Wolverine;

namespace WildGrowth.Configuration;

/// <summary>
///     Service collection extensions for handlers.
/// </summary>
public static class HandlersExtensions
{
    /// <summary>
    ///     Sets up Wolverine for handling commands, queries, and notifications.
    /// </summary>
    /// <param name="services"></param>
    /// <param name="host"></param>
    /// <param name="builderEnvironment"></param>
    /// <param name="configuration"></param>
    /// <param name="credentials"></param>
    public static void AddHandlingBuses(
        this IServiceCollection services,
        IHostBuilder host,
        IWebHostEnvironment builderEnvironment,
        IConfiguration configuration,
        TokenCredential credentials)
    {
        var applicationAssembly = typeof(ApplicationTargetAssembly).Assembly;
        var accessManagementAssembly = typeof(AccessManagementTargetAssembly).Assembly;

        // Add Wolverine for handling commands, queries and notifications
        host.UseWolverine(opts =>
        {
            // Configure the code generation load mode
            // See https://wolverine.netlify.app/guide/codegen.html for more details
            if (builderEnvironment.IsProduction())
            {
                opts.CodeGeneration.TypeLoadMode = TypeLoadMode.Static;
            }

            // Configure discovery
            opts
                .Discovery
                .DisableConventionalDiscovery()
                .IncludeAssembly(applicationAssembly)
                .IncludeAssembly(accessManagementAssembly)
                .CustomizeHandlerDiscovery(discovery =>
                {
                    discovery.Includes.Implements<IQueryHandler>();
                    discovery.Includes.Implements<ICommandHandler>();
                    discovery.Includes.Implements<INotificationHandler>();
                });

            // Configure middlewares
            opts
                .Policies
                .AddMiddleware<TransactionalOutboxMiddleware>(chain => chain.IsInstanceOf(typeof(ICommand<>)));

            // Configure logging
            opts
                .Policies
                .LogMessageStarting(LogLevel.Information);
            opts
                .Policies
                .MessageExecutionLogLevel(LogLevel.Information);
            opts
                .Policies
                .MessageSuccessLogLevel(LogLevel.Information);
            opts
                .Policies
                .ForMessagesOfType<InjectableObjectIdRequest>()
                .Audit(x => x.UserId);

            // TODO: validation middleware

            // TODO: Configure sb queue
        });

        // Add command, query and notification buses
        services.AddScoped<IRequestBus, RequestBus>();
        services.AddScoped<INotificationBus, NotificationBus>();
    }
}
