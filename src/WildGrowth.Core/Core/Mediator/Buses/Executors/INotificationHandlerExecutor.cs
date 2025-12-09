using Microsoft.Extensions.DependencyInjection;
using WildGrowth.Core.Mediator.Services;

namespace WildGrowth.Core.Mediator.Buses.Executors;

/// <summary>
///     Executor for handling <see cref="INotification"/>.
/// </summary>
internal interface INotificationHandlerExecutor
{
    /// <summary>
    ///     Handles the <see cref="INotification"/> by executing all registered <see cref="INotificationHandler{TNotification}"/>.
    /// </summary>
    /// <param name="notification"></param>
    /// <param name="serviceProvider"></param>
    /// <param name="loggerService"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task Handle(INotification notification, IServiceProvider serviceProvider, ILoggerService loggerService, CancellationToken cancellationToken = default);
}

/// <summary>
///     Implementation of <see cref="INotificationHandlerExecutor"/> that execute <see cref="INotificationHandler{TNotification}"/>.
/// </summary>
/// <typeparam name="TNotification"></typeparam>
internal class NotificationHandlerExecutor<TNotification> : INotificationHandlerExecutor
    where TNotification : INotification
{
    /// <inheritdoc />
    public Task Handle(INotification notification, IServiceProvider serviceProvider, ILoggerService loggerService, CancellationToken cancellationToken = default)
    {
        loggerService.LogPublishing<INotification>();

        return Parallel.ForEachAsync(
            serviceProvider.GetServices<INotificationHandler<TNotification>>(),
            cancellationToken,
            async (handler, ct) => await handler.HandleAsync((TNotification)notification, ct)
        );
    }
}
