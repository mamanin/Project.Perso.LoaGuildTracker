using Microsoft.Extensions.DependencyInjection;
using WildGrowth.Core.Mediator.Services;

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
    private readonly ILoggerService _loggerService;

    public NotificationHandlerWrapper(ILoggerService loggerService)
    {
        _loggerService = loggerService ?? throw new ArgumentNullException(nameof(loggerService));
    }

    /// <inheritdoc />
    public override Task Handle(INotification notification, IServiceProvider serviceProvider, CancellationToken cancellationToken = default)
    {
        _loggerService.LogPublished<TNotification>();
        
        return Parallel.ForEachAsync(
            serviceProvider.GetServices<INotificationHandler<TNotification>>(),
            cancellationToken,
            async (handler, ct) => await handler.HandleAsync((TNotification)notification, ct)
        );
    }
}
