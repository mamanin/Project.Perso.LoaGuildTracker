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
///     Service that listens to a Service Bus queue and processes <see cref="ResetCharacterTrackerCommand"/>.
/// </summary>
public class ResetCharacterTrackerQueueListenerService : ServiceBusQueueListenerService<ResetCharacterTrackerCommand, Unit>
{
    /// <inheritdoc />
    protected override string QueueListenerServiceName => nameof(ResetCharacterTrackerQueueListenerService);

    public ResetCharacterTrackerQueueListenerService(
        ILogger<ResetCharacterTrackerQueueListenerService> logger,
        IServiceProvider serviceProvider,
        ServiceBusClient serviceBusClient,
        IOptions<ServiceBusOptions> options)
        : base(logger, serviceProvider, serviceBusClient, options.Value.CharactersTrackerResetQueueName) { }

    /// <inheritdoc />
    protected override Task ProcessAsync(ResetCharacterTrackerCommand command, ICommandBus bus)
        => bus.InvokeAsync<ResetCharacterTrackerCommand, Unit>(command);
}
