using WildGrowth.Core.Mediator.Extensions;
using WildGrowth.Infrastructure;

namespace WildGrowth.Configuration;

/// <summary>
///     Service collection extensions for handlers.
/// </summary>
public static class HandlersExtensions
{
    /// <summary>
    ///     Sets up mediator for handling commands, queries, and notifications.
    /// </summary>
    /// <param name="services"></param>
    public static void AddHandlingBuses(
        this IServiceCollection services)
    {
        var applicationAssembly = typeof(ApplicationTargetAssembly).Assembly;
        var accessManagementAssembly = typeof(AccessManagementTargetAssembly).Assembly;

        services.AddMediator(config =>
        {
            config
                .Discovery
                .RegisterAssembly(applicationAssembly)
                .RegisterAssembly(accessManagementAssembly);

            config
                .Behavior
                .RegisterBehavior(typeof(TransactionalOutboxBehavior<,>));

            config
                .Policies
                .EnableLogging()
                .ConfigureErrorLog(LogLevel.Error);
        });
    }
}
