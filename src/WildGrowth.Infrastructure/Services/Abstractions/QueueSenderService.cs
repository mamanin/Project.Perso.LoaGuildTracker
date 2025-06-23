using System.Text.Json;
using Azure.Messaging.ServiceBus;
using WildGrowth.BusinessEvents.Abstractions;

namespace WildGrowth.Services.Abstractions;

public class QueueSenderService : IQueueSenderService 
{
    private readonly ServiceBusSender _sender;

    protected QueueSenderService(
        ServiceBusClient serviceBusClient,
        string queueName)
    {
        _sender = serviceBusClient.CreateSender(queueName) ?? throw new ArgumentNullException(nameof(serviceBusClient));
    }

    public Task SendMessagesAsync<T>(IEnumerable<T> messages, int delay = 0, CancellationToken cancellationToken = default) where T : BusinessEvent
        => _sender.SendMessagesAsync(
            messages.Select((message, index) => new ServiceBusMessage(JsonSerializer.Serialize(message))
            {
                ScheduledEnqueueTime = DateTimeOffset.Now.AddMinutes(index * delay),
            }),
            cancellationToken
        );
}
