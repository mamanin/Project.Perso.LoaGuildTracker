using WildGrowth.Core.Mediator.Busses;

namespace WildGrowth.Core.Mediator.Abstractions;

/// <summary>
///     Represents a notification that can be handled by the <see cref="NotificationBus"/>.
/// </summary>
public interface INotification;

/// <summary>
///     Represents the default handler for a notification.
/// </summary>
/// <remarks>
///     This interface is used for configuring the <see cref="Wolverine"/>.
///     To implement a <see cref="INotification"/> handler, use the <see cref="INotificationHandler{TNotification}" /> interface.
/// </remarks>
public interface INotificationHandler;

/// <summary>
///     Represents a handler for a notification.
/// </summary>
/// <typeparam name="TNotification"></typeparam>
/// TODO: remark on wolverine workflow
public interface INotificationHandler<in TNotification> : INotificationHandler
    where TNotification : INotification
{
    /// <summary>
    ///     Handles the <see cref="INotification"/>.
    /// </summary>
    /// <param name="notification"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task HandleAsync(TNotification notification, CancellationToken cancellationToken = default);
}
