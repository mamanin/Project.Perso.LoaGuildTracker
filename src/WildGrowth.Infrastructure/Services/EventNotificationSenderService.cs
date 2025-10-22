using System.Text.Json;
using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Options;
using WildGrowth.BusinessEvents.Abstractions;
using WildGrowth.Options;
using WildGrowth.Services.Abstractions;

namespace WildGrowth.Services;

/// <summary>
///     Service for sending <see cref="BusinessEvent"/> events to the event notification queue.
/// </summary>
public class EventNotificationSenderService : QueueSenderService, IEventNotificationSenderService
{
    public EventNotificationSenderService(
        ServiceBusClient serviceBusClient,
        IOptions<ServiceBusOptions> options)
        : base(serviceBusClient, options.Value.EventNotificationQueueName) { }

    /// <inheritdoc />
    public Task SendMessageAsync<T>(T message, CancellationToken cancellationToken = default)
        where T : NotificationEvent
        => base.SendMessageAsync(
            new ServiceBusMessage(JsonSerializer.Serialize(message)),
            cancellationToken
        );
}
