using Azure.Messaging.ServiceBus;
using WildGrowth.BusinessEvents.Abstractions;

namespace WildGrowth.Services.Abstractions;

/// <summary>
///     Service for sending <see cref="BusinessEvent"/>s to a Service Bus queue.
/// </summary>
public class QueueSenderService
{
    private readonly ServiceBusSender _sender;

    protected QueueSenderService(ServiceBusClient serviceBusClient, string queueName)
    {
        _sender = serviceBusClient.CreateSender(queueName) ?? throw new ArgumentNullException(nameof(serviceBusClient));
    }

    /// <summary>
    ///     Sends a single <see cref="BusinessEvent"/> to the queue.
    /// </summary>
    /// <param name="message"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    protected Task SendMessageAsync(ServiceBusMessage message, CancellationToken cancellationToken = default)
        => SendMessagesAsync([message], cancellationToken);

    /// <summary>
    ///     Sends a collection of <see cref="BusinessEvent"/>s to the queue.
    /// </summary>
    /// <param name="messages"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    protected Task SendMessagesAsync(IEnumerable<ServiceBusMessage> messages, CancellationToken cancellationToken = default)
        => _sender.SendMessagesAsync(messages, cancellationToken);
}
