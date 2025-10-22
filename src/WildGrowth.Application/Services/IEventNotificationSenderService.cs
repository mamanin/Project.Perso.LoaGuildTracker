using WildGrowth.BusinessEvents.Abstractions;

namespace WildGrowth.Services;

/// <summary>
///     Service for sending <see cref="BusinessEvent"/> events to the event notification queue.
/// </summary>
public interface IEventNotificationSenderService
{
    /// <summary>
    ///     Sends a <see cref="NotificationEvent"/> event to the event notification queue.
    /// </summary>
    /// <param name="message"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task SendMessageAsync<T>(T message, CancellationToken cancellationToken = default)
            where T : NotificationEvent;
}
