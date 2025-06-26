using System.Text.Json;
using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Options;
using WildGrowth.BusinessEvents.Abstractions;
using WildGrowth.Options;
using WildGrowth.Services.Abstractions;

namespace WildGrowth.Services;

/// <summary>
///     Service for sending <see cref="BusinessEvent"/>s to the characters tracker reset queue.
/// </summary>
public class CharacterTrackerResetQueueSenderService : QueueSenderService, ICharacterTrackerResetQueueSenderService
{
    public CharacterTrackerResetQueueSenderService(
        ServiceBusClient serviceBusClient,
        IOptions<ServiceBusOptions> options)
        : base(serviceBusClient, options.Value.CharactersTrackerResetQueueName) { }

    /// <inheritdoc />
    public Task SendMessagesAsync<T>(IEnumerable<T> messages, int numberPerBatch = 1, int batchDelay = 0, CancellationToken cancellationToken = default)
        where T : BusinessEvent
        => base.SendMessagesAsync(
            messages.Select((message, index) => new ServiceBusMessage(JsonSerializer.Serialize(message))
            {
                ScheduledEnqueueTime = DateTimeOffset.Now.AddMinutes(index % numberPerBatch * batchDelay),
            }),
            cancellationToken
        );
}
