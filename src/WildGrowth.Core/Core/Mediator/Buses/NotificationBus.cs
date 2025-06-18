using WildGrowth.Core.Mediator.Buses.Executors;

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

    public NotificationBus(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
    }

    /// <inheritdoc />
    public Task PublishAsync<TNotification>(TNotification notification, CancellationToken cancellationToken = default)
        where TNotification : INotification
    {
        return Executor(cancellationToken);
        
        Task Executor(CancellationToken ct = default)
        {
            var executorType = typeof(NotificationHandlerExecutor<>).MakeGenericType(notification.GetType());
            var executor = Activator.CreateInstance(executorType) ?? throw new InvalidOperationException($"Could not create wrapper for type {notification.GetType()}");
            return ((NotificationHandlerExecutor)executor).Handle(notification, _serviceProvider, ct);
        };
    }
}
