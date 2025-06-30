using System.Text.Json;
using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using WildGrowth.Core.Mediator;
using WildGrowth.Core.Mediator.Buses;
using WildGrowth.Extensions;

namespace WildGrowth.Services.Abstractions;

/// <summary>
///     Interface for a service that listens to a Service Bus queue and processes <see cref="ICommand{TResult}"/>.
/// </summary>
public interface IServiceBusQueueListenerService : IAsyncDisposable
{
    /// <summary>
    ///     Starts listening to the Service Bus queue and processes incoming messages.
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task StartListeningAsync(CancellationToken cancellationToken = default);

    /// <summary>
    ///     Stops listening to the Service Bus queue and stops processing incoming messages.
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task StopListeningAsync(CancellationToken cancellationToken = default);
}

/// <summary>
///     Service that listens to a Service Bus queue and processes <see cref="ICommand{TResult}"/>.
/// </summary>
/// <typeparam name="TCommand"></typeparam>
/// <typeparam name="TResult"></typeparam>
public abstract class ServiceBusQueueListenerService<TCommand, TResult> : IServiceBusQueueListenerService
    where TCommand : ICommand<TResult>
{
    /// <summary>
    ///     Name of the Service Bus queue listener service, used for logging and identification purposes.
    /// </summary>
    protected abstract string QueueListenerServiceName { get; }

    private bool _disposed;

    private readonly ILogger<ServiceBusQueueListenerService<TCommand, TResult>> _logger;
    private readonly IServiceProvider _serviceProvider;
    private readonly ServiceBusProcessor _processor;

    protected ServiceBusQueueListenerService(
        ILogger<ServiceBusQueueListenerService<TCommand, TResult>> logger,
        IServiceProvider serviceProvider,
        ServiceBusClient serviceBusClient,
        string queueName)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));

        ArgumentNullException.ThrowIfNull(serviceBusClient);
        _processor = serviceBusClient.CreateProcessor(queueName);

        _processor.ProcessMessageAsync += ProcessMessageAsync;
        _processor.ProcessErrorAsync += ProcessErrorAsync;
    }

    /// <inheritdoc />
    public Task StartListeningAsync(CancellationToken cancellationToken = default)
        => _processor.StartProcessingAsync(cancellationToken);

    /// <inheritdoc />
    public Task StopListeningAsync(CancellationToken cancellationToken = default)
        => _processor.StopProcessingAsync(cancellationToken);

    /// <summary>
    ///     Abstract method to process the command using the provided handler.
    /// </summary>
    /// <param name="command"></param>
    /// <param name="bus"></param>
    /// <returns></returns>
    protected abstract Task ProcessAsync(TCommand command, ICommandBus bus);

    /// <summary>
    ///     Processes the incoming message from the Service Bus queue.
    /// </summary>
    /// <param name="args"></param>
    private async Task ProcessMessageAsync(ProcessMessageEventArgs args)
    {
        _logger.InfoProcessingQueueMessageStarting(DateTime.Now, QueueListenerServiceName, typeof(TCommand).Name, args.Message.MessageId);

        var command = args.Message.Body.ToObjectFromJson<TCommand>();

        ArgumentNullException.ThrowIfNull(command);

        using var scope = _serviceProvider.CreateScope();
        var bus = scope.ServiceProvider.GetRequiredService<ICommandBus>();

        await ProcessAsync(command, bus);

        _logger.InfoProcessingQueueMessageEnded(DateTime.Now, QueueListenerServiceName, typeof(TCommand).Name, args.Message.MessageId);
    }

    /// <summary>
    ///     Processes any errors that occur during message processing.
    /// </summary>
    /// <param name="args"></param>
    /// <returns></returns>
    private Task ProcessErrorAsync(ProcessErrorEventArgs args)
    {
        _logger.ErrorProcessingQueueMessageFailed(DateTime.Now, QueueListenerServiceName, typeof(TCommand).Name, args.Exception);

        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        if (_disposed)
            return;

        if (_processor.IsClosed)
            return;

        await _processor.DisposeAsync();
        _disposed = true;
    }
}
