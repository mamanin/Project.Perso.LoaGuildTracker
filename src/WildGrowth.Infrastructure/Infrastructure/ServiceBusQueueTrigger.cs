using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using WildGrowth.Core.Mediator;
using WildGrowth.Extensions;
using WildGrowth.Services.Abstractions;

namespace WildGrowth.Infrastructure;

/// <summary>
///     Background service that listens to a service bus queue for commands of type <typeparamref name="TCommand"/> and processes them.
/// </summary>
/// <typeparam name="TCommand"></typeparam>
/// <typeparam name="TResult"></typeparam>
public abstract class ServiceBusQueueTrigger<TCommand, TResult> : BackgroundService
    where TCommand : ICommand<TResult>
{
    /// <summary>
    ///     Name of the background service, used for logging and identification purposes.
    /// </summary>
    protected abstract string QueueTriggerName { get; }

    private readonly ILogger<ServiceBusQueueTrigger<TCommand, TResult>> _logger;
    private readonly IQueueListenerService _queueListenerService;

    protected ServiceBusQueueTrigger(
        ILogger<ServiceBusQueueTrigger<TCommand, TResult>> logger,
        IQueueListenerService queueListenerService)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _queueListenerService = queueListenerService ?? throw new ArgumentNullException(nameof(queueListenerService));
    }

    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.InfoBackgroundServiceStarting(DateTime.Now, QueueTriggerName);

        try
        {
            await _queueListenerService.StartListeningAsync(stoppingToken);
        }
        catch (Exception ex)
        {
            _logger.ErrorBackgroundServiceFailed(DateTime.Now, QueueTriggerName, ex.Message);
            throw;
        }
    }

    /// <inheritdoc />
    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.InfoBackgroundServiceEnded(DateTime.Now, QueueTriggerName);

        try
        {
            await _queueListenerService.StopListeningAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.ErrorBackgroundServiceFailed(DateTime.Now, QueueTriggerName, ex.Message);
            throw;
        }

        await base.StopAsync(cancellationToken);
    }
}
