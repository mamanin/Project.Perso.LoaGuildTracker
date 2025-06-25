using WildGrowth.Core.Mediator;
using WildGrowth.Extensions;
using WildGrowth.Services.Abstractions;

namespace WildGrowth.BackgroundServices.Abstractions;

/// <summary>
///     Background service that listens to a service bus queue for commands of type <typeparamref name="TCommand"/> and processes them.
/// </summary>
/// <typeparam name="TCommand"></typeparam>
/// <typeparam name="TResult"></typeparam>
public abstract class ServiceBusQueueBackgroundService<TCommand, TResult> : BackgroundService
    where TCommand : ICommand<TResult>
{
    /// <summary>
    ///     Name of the background service, used for logging and identification purposes.
    /// </summary>
    protected abstract string BackgroundServiceName { get; }
    
    private readonly ILogger<ServiceBusQueueBackgroundService<TCommand, TResult>> _logger;
    private readonly IServiceBusQueueListenerService _queueListenerService;

    protected ServiceBusQueueBackgroundService(
        ILogger<ServiceBusQueueBackgroundService<TCommand, TResult>> logger,
        IServiceBusQueueListenerService queueListenerService)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _queueListenerService = queueListenerService ?? throw new ArgumentNullException(nameof(queueListenerService));
    }

    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.InfoBackgroundServiceStarting(DateTime.Now, BackgroundServiceName);

        try
        {
            await _queueListenerService.StartListeningAsync(stoppingToken);
        }
        catch (Exception e)
        {
            _logger.ErrorBackgroundServiceFailed(DateTime.Now, BackgroundServiceName, e.Message);
            throw;
        }
    }

    /// <inheritdoc />
    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.InfoBackgroundServiceEnded(DateTime.Now, BackgroundServiceName);

        try
        {
            await _queueListenerService.StopListeningAsync(cancellationToken);
        }
        catch (Exception e)
        {
            _logger.ErrorBackgroundServiceFailed(DateTime.Now, BackgroundServiceName, e.Message);
            throw;
        }

        await base.StopAsync(cancellationToken);
    }
}
