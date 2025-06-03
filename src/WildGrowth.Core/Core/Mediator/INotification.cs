namespace WildGrowth.Core.Mediator;

/// <summary>
///     Represents a notification that can be handled by the mediator.
/// </summary>
public interface INotification;

/// <summary>
///     Represents the default handler for a notification.
/// </summary>
/// <remarks>
///     Use this interface for configuring the mediator.
///     To implement a notification handler, use the <see cref="INotificationHandler{TNotification}" /> interface.
/// </remarks>
public interface INotificationHandler;

/// <summary>
///     Represents a handler for a notification.
/// </summary>
/// <typeparam name="TNotification"></typeparam>
public interface INotificationHandler<in TNotification> : INotificationHandler
    where TNotification : INotification
{
    /// <summary>
    ///     Handles the notification.
    /// </summary>
    /// <param name="notification"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task HandleAsync(TNotification notification, CancellationToken cancellationToken = default);
}
