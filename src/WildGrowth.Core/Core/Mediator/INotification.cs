namespace WildGrowth.Core.Mediator;

/// <summary>
///     Interface for a notification that can be handled by a <see cref="INotificationHandler{TNotification}"/>.
/// </summary>
public interface INotification;

/// <summary>
///     Interface for a handler that processes a <see cref="INotification"/>.
/// </summary>
/// <typeparam name="TNotification"></typeparam>
public interface INotificationHandler<in TNotification>
    where TNotification : INotification
{
    /// <summary>
    ///     Handles the specified <see cref="INotification"/>.
    /// </summary>
    /// <param name="notification"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task HandleAsync(TNotification notification, CancellationToken cancellationToken = default);
}
