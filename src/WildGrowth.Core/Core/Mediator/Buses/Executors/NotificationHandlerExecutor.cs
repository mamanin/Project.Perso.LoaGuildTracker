using Microsoft.Extensions.DependencyInjection;
using WildGrowth.Core.Mediator.Services;

namespace WildGrowth.Core.Mediator.Buses.Executors;

/// <summary>
///     Executor for handling <see cref="INotification"/>.
/// </summary>
internal abstract class NotificationHandlerExecutor
{
    /// <summary>
    ///     Handles the <see cref="INotification"/> by executing all registered <see cref="INotificationHandler{TNotification}"/>.
    /// </summary>
    /// <param name="notification"></param>
    /// <param name="serviceProvider"></param>
    /// <param name="loggerService"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public abstract Task Handle(INotification notification, IServiceProvider serviceProvider, ILoggerService loggerService, CancellationToken cancellationToken = default);
}

/// <summary>
///     Implementation of <see cref="NotificationHandlerExecutor"/> that execute <see cref="INotificationHandler{TNotification}"/>.
/// </summary>
/// <typeparam name="TNotification"></typeparam>
internal class NotificationHandlerExecutor<TNotification> : NotificationHandlerExecutor
    where TNotification : INotification
{
    /// <inheritdoc />
    public override Task Handle(INotification notification, IServiceProvider serviceProvider, ILoggerService loggerService, CancellationToken cancellationToken = default)
    {
        loggerService.LogPublishing<INotification>();
        
        return Parallel.ForEachAsync(
            serviceProvider.GetServices<INotificationHandler<TNotification>>(),
            cancellationToken,
            async (handler, ct) => await handler.HandleAsync((TNotification)notification, ct)
        );
    }
}
