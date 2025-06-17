using Microsoft.Extensions.DependencyInjection;

namespace WildGrowth.Core.Mediator.Buses.Wrappers;

/// <summary>
///     Wrapper for handling <see cref="INotification"/>.
/// </summary>
internal abstract class NotificationHandlerWrapper
{
    /// <summary>
    ///     Handles the <see cref="INotification"/> by invoking all registered <see cref="INotificationHandler{TNotification}"/>.
    /// </summary>
    /// <param name="notification"></param>
    /// <param name="serviceProvider"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public abstract Task Handle(INotification notification, IServiceProvider serviceProvider, CancellationToken cancellationToken = default);
}

/// <summary>
///     Implementation of <see cref="NotificationHandlerWrapper"/> that handles <typeparamref name="TNotification"/>.
/// </summary>
/// <typeparam name="TNotification"></typeparam>
internal class NotificationHandlerWrapper<TNotification> : NotificationHandlerWrapper
    where TNotification : INotification
{
    /// <inheritdoc />
    public override Task Handle(INotification notification, IServiceProvider serviceProvider, CancellationToken cancellationToken = default)
        => Parallel.ForEachAsync(
            serviceProvider.GetServices<INotificationHandler<TNotification>>(),
            cancellationToken,
            async (handler, ct) => await handler.HandleAsync((TNotification)notification, ct)
        );
}
