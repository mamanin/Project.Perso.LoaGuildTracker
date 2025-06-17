using Microsoft.Extensions.DependencyInjection;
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

    public NotificationBus(IServiceProvider serviceProvider, ILoggerService loggerService)
    {
        _serviceProvider = serviceProvider;
        _loggerService = loggerService;
    }

    /// <inheritdoc />
    public Task PublishAsync<TNotification>(TNotification notification, CancellationToken cancellationToken = default)
        where TNotification : INotification
    {
        var notificationType = notification.GetType();

        _loggerService.LogPublished(notificationType);

        return Parallel.ForEachAsync(
            (IEnumerable<INotificationHandler<TNotification>>)_serviceProvider.GetServices(typeof(INotificationHandler<>).MakeGenericType(notificationType)),
            cancellationToken,
            async (handler, ct) => await handler.HandleAsync(notification, ct)
        );
    }
}
