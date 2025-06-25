using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using WildGrowth.Application.Commands;
using WildGrowth.Core.Mediator;
using WildGrowth.Core.Mediator.Buses;
using WildGrowth.Core.Mediator.Models;
using WildGrowth.Options;
using WildGrowth.Services.Abstractions;

namespace WildGrowth.Services;

/// <summary>
///     Service that listens to a Service Bus queue and processes <see cref="CharacterTrackerResetCommand"/>.
/// </summary>
public class CharacterTrackerResetQueueListenerService : ServiceBusQueueListenerService<CharacterTrackerResetCommand, Unit>
{
    /// <inheritdoc />
    protected override string QueueListenerServiceName => nameof(CharacterTrackerResetQueueListenerService);
    
    public CharacterTrackerResetQueueListenerService(
        ILogger<CharacterTrackerResetQueueListenerService> logger,
        IServiceProvider serviceProvider,
        ServiceBusClient serviceBusClient,
        IOptions<ServiceBusOptions> options)
        : base(logger, serviceProvider, serviceBusClient, options.Value.CharactersTrackerResetQueueName) { }

    /// <inheritdoc />
    protected override Task ProcessAsync(CharacterTrackerResetCommand command, ICommandBus bus)
        => bus.InvokeAsync<CharacterTrackerResetCommand, Unit>(command);
}
