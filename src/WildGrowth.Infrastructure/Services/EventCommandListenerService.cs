using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using WildGrowth.Application.Commands.Abstractions;
using WildGrowth.BusinessEvents.Objects;
using WildGrowth.Core.Mediator.Buses;
using WildGrowth.Options;
using WildGrowth.Services.Abstractions;

namespace WildGrowth.Services;

/// <summary>
///     Service that listens to a Service Bus queue and processes <see cref="DiscordCommand"/>s.
/// </summary>
public class EventCommandListenerService : QueueListenerService<DiscordCommand, DiscordResult>
{
    /// <inheritdoc />
    protected override string QueueListenerName => nameof(EventCommandListenerService);

    public EventCommandListenerService(
        ILogger<EventCommandListenerService> logger,
        IServiceProvider serviceProvider,
        ServiceBusClient serviceBusClient,
        IOptions<ServiceBusOptions> options)
        : base(logger, serviceProvider, serviceBusClient, options.Value.EventCommandQueueName) { }

    /// <inheritdoc />
    protected override Task ProcessAsync(DiscordCommand command, ICommandBus bus)
        => bus.InvokeAsync<DiscordCommand, DiscordResult>(command);
}
