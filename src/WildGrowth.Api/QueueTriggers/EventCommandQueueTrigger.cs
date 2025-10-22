using WildGrowth.Application.Commands.Abstractions;
using WildGrowth.BusinessEvents.Objects;
using WildGrowth.Constants;
using WildGrowth.Infrastructure;
using WildGrowth.Services.Abstractions;

namespace WildGrowth.QueueTriggers;

/// <summary>
///     Background service that listens to a service bus queue for <see cref="DiscordCommand"/> and processes them.
/// </summary>
public class EventCommandQueueTrigger : ServiceBusQueueTrigger<DiscordCommand, DiscordResult>
{
    /// <inheritdoc />
    protected override string QueueTriggerName => nameof(EventCommandQueueTrigger);

    public EventCommandQueueTrigger(
        ILogger<EventCommandQueueTrigger> logger,
        [FromKeyedServices(QueueListenerKeys.EventCommandQueueListener)]
        IQueueListenerService queueListenerService)
        : base(logger, queueListenerService) { }
}
