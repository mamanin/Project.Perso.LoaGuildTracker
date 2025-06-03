using Wolverine;

namespace WildGrowth.Core.Mediator.Busses;

/// <summary>
///     Interface for handling notifications in a decoupled way.
/// </summary>
public interface INotificationBus
{
    /// <summary>
    ///     Send a notification asynchronously to the handler.
    /// </summary>
    /// <param name="notification"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task PublishNotificationAsync(INotification notification, CancellationToken cancellationToken = default);
}

/// <summary>
///     Notification bus implementation.
/// </summary>
public class NotificationBus : INotificationBus
{
    private readonly IMessageBus _messageBus;

    public NotificationBus(IMessageBus messageBus)
    {
        _messageBus = messageBus ?? throw new ArgumentNullException(nameof(messageBus));
    }

    /// <inheritdoc />
    public async Task PublishNotificationAsync(INotification notification, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        await _messageBus.PublishAsync(notification);
    }
}
