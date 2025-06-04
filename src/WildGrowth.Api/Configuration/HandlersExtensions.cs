using System.Windows.Input;
using Azure.Core;
using WildGrowth.Core.Mediator.Abstractions;
using WildGrowth.Core.Mediator.Busses;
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
    /// <param name="configuration"></param>
    /// <param name="credentials"></param>
    public static void AddHandlingBuses(
        this IServiceCollection services,
        IHostBuilder host,
        IConfiguration configuration,
        TokenCredential credentials)
    {
        var applicationAssembly = typeof(ApplicationTargetAssembly).Assembly;
        var accessManagementAssembly = typeof(AccessManagementTargetAssembly).Assembly;

        // Add Wolverine for handling commands, queries and notifications
        host.UseWolverine(opts =>
        {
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
                .ForMessagesOfType<ICommand>()
                .AddMiddleware<TransactionalOutboxMiddleware>();

            // TODO: Configure sb queue
        });

        // Add command, query and notification buses
        services.AddScoped<IRequestBus, RequestBus>();
        services.AddScoped<INotificationBus, NotificationBus>();
    }
}
