using System.Collections.Concurrent;
using WildGrowth.Core.Mediator.Buses.Wrappers;
using WildGrowth.Core.Mediator.Services;

namespace WildGrowth.Core.Mediator.Buses;

/// <summary>
///     Interface for a notification bus that allows publishing <see cref="INotification"/> to the registered <see cref="INotificationHandler{TNotification}"/>.
/// </summary>
public interface INotificationBus
{
    /// <summary>
    ///     Publishes a <see cref="INotification"/> to all registered <see cref="INotificationHandler{TNotification}"/>.
    /// </summary>
    /// <param name="notification"></param>
    /// <param name="cancellationToken"></param>
    /// <typeparam name="TNotification"></typeparam>
    /// <returns></returns>
    Task PublishAsync<TNotification>(TNotification notification, CancellationToken cancellationToken = default)
        where TNotification : INotification;
}

/// <summary>
///     Bus for publishing <see cref="INotification"/> to the registered <see cref="INotificationHandler{TNotification}"/>.
/// </summary>
public class NotificationBus : INotificationBus
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILoggerService _loggerService;

    /// <summary>
    ///     Concurrent dictionary to cache <see cref="INotificationHandler{TNotification}"/> by type.
    /// </summary>
    private static readonly ConcurrentDictionary<Type, NotificationHandlerWrapper> _notificationHandlers = [];

    public NotificationBus(IServiceProvider serviceProvider, ILoggerService loggerService)
    {
        _serviceProvider = serviceProvider;
        _loggerService = loggerService;
    }

    /// <inheritdoc />
    public Task PublishAsync<TNotification>(TNotification notification, CancellationToken cancellationToken = default)
        where TNotification : INotification
    {
        _loggerService.LogPublished(notification.GetType());

        var handler = _notificationHandlers.GetOrAdd(
            notification.GetType(),
            static notificationType =>
            {
                var wrapperType = typeof(NotificationHandlerWrapper<>).MakeGenericType(notificationType);
                var wrapper = Activator.CreateInstance(wrapperType) ?? throw new InvalidOperationException($"Could not create wrapper for type {notificationType}");
                return (NotificationHandlerWrapper)wrapper;
            }
        );

        return handler.Handle(notification, _serviceProvider, cancellationToken);
    }
}
