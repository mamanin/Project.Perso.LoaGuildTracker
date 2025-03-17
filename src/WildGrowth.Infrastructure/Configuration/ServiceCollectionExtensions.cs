using System.Reflection;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using WildGrowth.Application;
using WildGrowth.Infrastructure.Behaviors;

namespace WildGrowth.Configuration;

/// <summary>
///     Service collection extensions.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    ///     Add handling buses to the service collection.
    /// </summary>
    /// <param name="services"></param>
    /// <param name="targetAssembly"></param>
    /// <returns></returns>
    public static void AddHandlingBuses(this IServiceCollection services, Assembly targetAssembly)
    {
        // Add mediatR and register all handlers
        services.AddMediatR(
            c => c.RegisterServicesFromAssembly(targetAssembly)
        );

        // Add unit of work behaviors
        services.TryAddTransientExact(typeof(IPipelineBehavior<,>), typeof(UnitOfWorkApplicationBehavior<,>));
        services.TryAddTransientExact(typeof(IPipelineBehavior<,>), typeof(UnitOfWorkTableBehavior<,>));

        // Add command and query buses
        services.AddScoped<ICommandBus, CommandBus>();
        services.AddScoped<IQueryBus, QueryBus>();

        // Register all query handler in target assembly
        services.RegisterAllHandlers(
            targetAssembly,
            typeof(IQueryHandler<,>)
        );
    }

    /// <summary>
    ///     Adds a new transient registration to the service collection only when no existing registration of the same service type and implementation type exists.
    ///     In contrast to TryAddTransient, which only checks the service type.
    /// </summary>
    /// <param name="services">The service collection</param>
    /// <param name="serviceType">Service type</param>
    /// <param name="implementationType">Implementation type</param>
    private static void TryAddTransientExact(this IServiceCollection services, Type serviceType, Type implementationType)
    {
        if (services.Any(reg => reg.ServiceType == serviceType && reg.ImplementationType == implementationType))
            return;

        services.AddTransient(serviceType, implementationType);
    }

    /// <summary>
    ///     Register all handler of a given type.
    /// </summary>
    /// <param name="services"></param>
    /// <param name="targetAssembly"></param>
    /// <param name="handlerType"></param>
    private static void RegisterAllHandlers(this IServiceCollection services, Assembly targetAssembly, Type handlerType)
    {
        // Find all types implementing the given interface aka handlerType
        var handlerImplementations = targetAssembly
            .DefinedTypes
            .Where(
                t =>
                    t is { IsClass: true, IsAbstract: false } &&
                    t
                        .GetInterfaces()
                        .Any(
                            i =>
                                i.IsGenericType &&
                                i.GetGenericTypeDefinition() == handlerType
                        )
            );

        foreach (var handlerImplementation in handlerImplementations)
        {
            // for each type find every interface implemented, if a handler implement more than one handler interface
            var handlerInterfaces = handlerImplementation
                .GetInterfaces()
                .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == handlerType);

            // Register each interface separatly
            foreach (var handlerInterface in handlerInterfaces)
                services.Add(
                    new ServiceDescriptor(
                        handlerInterface,
                        handlerImplementation,
                        ServiceLifetime.Scoped
                    )
                );
        }
    }
}
