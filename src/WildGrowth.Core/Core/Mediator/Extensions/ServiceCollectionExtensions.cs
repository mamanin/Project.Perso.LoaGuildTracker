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
    /// <param name="services"></param>
    extension(IServiceCollection services)
    {
        /// <summary>
        ///     Configures and adds the mediator services to the <see cref="IServiceCollection"/>.
        /// </summary>
        /// <param name="configure"></param>
        public void AddMediator(Action<MediatorConfiguration> configure)
        {
            var configuration = new MediatorConfiguration();
            configure(configuration);

            services.AddScoped<IQueryBus, QueryBus>();
            services.AddScoped<ICommandBus, CommandBus>();
            services.AddScoped<INotificationBus, NotificationBus>();
            services.AddSingleton<ILoggerService, LoggerService>();

            configuration
                .Behavior
                .BehaviorTypes
                .ForEach(type => services.AddTransient(typeof(IPipelineBehavior<,>), type));

            if (configuration.Policies.IsLoggingEnabled)
            {
                services.AddSingleton(configuration.Policies.LoggerConfiguration);
                services.AddSingleton(typeof(IPipelineBehavior<,>), typeof(RequestLoggerBehavior<,>));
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
        }

        /// <summary>
        ///     Registers all types that implement the specified handler type from the target assembly.
        /// </summary>
        /// <param name="targetAssembly"></param>
        /// <param name="handlerType"></param>
        private void RegisterTypedHandlers(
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
}
