using WildGrowth.Application.Commands;
using WildGrowth.Constants;
using WildGrowth.Core.Mediator.Models;
using WildGrowth.Infrastructure;
using WildGrowth.Services.Abstractions;

namespace WildGrowth.QueueTriggers;

/// <summary>
///     Background service that listens to a service bus queue for <see cref="ResetCharacterTrackerCommand"/> and processes them.
/// </summary>
public class ResetCharacterTrackerQueueTrigger : ServiceBusQueueTrigger<ResetCharacterTrackerCommand, Unit>
{
    /// <inheritdoc />
    protected override string QueueTriggerName => nameof(ResetCharacterTrackerQueueTrigger);

    public ResetCharacterTrackerQueueTrigger(
        ILogger<ResetCharacterTrackerQueueTrigger> logger,
        [FromKeyedServices(QueueListenerKeys.ResetCharacterTrackerQueueListener)]
        IQueueListenerService queueListenerService)
        : base(logger, queueListenerService) { }
}
