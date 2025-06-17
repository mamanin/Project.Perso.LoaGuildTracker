using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using WildGrowth.Core.Mediator.Behaviors;
using WildGrowth.Core.Mediator.Behaviors.Abstractions;
using WildGrowth.Core.Mediator.Buses;
using WildGrowth.Core.Mediator.Configurations;
using WildGrowth.Core.Mediator.Services;

namespace WildGrowth.Core.Mediator.Extensions;

/// <summary>
///     Extension methods for <see cref="IServiceCollection"/> to register mediator services.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    ///     Configures and adds the mediator services to the <see cref="IServiceCollection"/>.
    /// </summary>
    /// <param name="services"></param>
    /// <param name="configure"></param>
    public static void AddMediator(this IServiceCollection services, Action<MediatorConfiguration> configure)
    {
        var configuration = new MediatorConfiguration();
        configure(configuration);

        services.AddScoped<IQueryBus, QueryBus>();
        services.AddScoped<ICommandBus, CommandBus>();
        services.AddScoped<INotificationBus, NotificationBus>();
        services.AddScoped<ILoggerService, LoggerService>();

        if (configuration.Policies.IsLoggingEnabled)
        {
            services.AddSingleton(configuration.Policies.LoggerConfiguration);
            // TODO: singleton in api ?
            services.AddScoped(typeof(IPipelineBehavior<,>), typeof(RequestLoggerBehavior<,>));
        }

        configuration
            .Discovery
            .Assemblies
            .ForEach(assembly =>
            {
                services.RegisterTypedHandlers(assembly, typeof(ICommandHandler<,>));
                services.RegisterTypedHandlers(assembly, typeof(IQueryHandler<,>));
                services.RegisterTypedHandlers(assembly, typeof(INotificationHandler<>));
            });

        configuration
            .Behavior
            .BehaviorTypes
            .ForEach(type => services.AddTransient(typeof(IPipelineBehavior<,>), type));
    }

    /// <summary>
    ///     Registers all types that implement the specified handler type from the target assembly.
    /// </summary>
    /// <param name="services"></param>
    /// <param name="targetAssembly"></param>
    /// <param name="handlerType"></param>
    private static void RegisterTypedHandlers(
        this IServiceCollection services,
        Assembly targetAssembly,
        Type handlerType)
        => targetAssembly
            .GetTypes()
            .Where(type =>
                type is { IsClass: true, IsAbstract: false }
                && type
                    .GetInterfaces()
                    .Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == handlerType))
            .ToList()
            .ForEach(type => type
                .GetInterfaces()
                .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == handlerType)
                .ToList()
                .ForEach(it => services.AddScoped(it, type))
            );
}
