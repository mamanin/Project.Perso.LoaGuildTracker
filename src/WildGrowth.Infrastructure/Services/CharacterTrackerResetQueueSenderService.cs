using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Options;
using WildGrowth.BusinessEvents.Abstractions;
using WildGrowth.Options;
using WildGrowth.Services.Abstractions;

namespace WildGrowth.Services;

/// <summary>
///     Service for sending <see cref="BusinessEvent"/>s to the characters tracker reset queue.
/// </summary>
public class CharacterTrackerResetQueueSenderService : QueueSenderService
{
    public CharacterTrackerResetQueueSenderService(
        ServiceBusClient serviceBusClient,
        IOptions<ServiceBusOptions> options)
        : base(serviceBusClient, options.Value.CharactersTrackerResetQueueName) { }
}
