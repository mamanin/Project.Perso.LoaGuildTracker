using WildGrowth.Application.Commands;
using WildGrowth.BackgroundServices.Abstractions;
using WildGrowth.Core.Mediator.Models;
using WildGrowth.Services.Abstractions;

namespace WildGrowth.BackgroundServices;

/// <summary>
///     Background service that listens to a service bus queue for <see cref="ResetCharacterTrackerCommand"/> and processes them.
/// </summary>
public class ResetCharacterTrackerQueueBackgroundService : ServiceBusQueueBackgroundService<ResetCharacterTrackerCommand, Unit>
{
    /// <inheritdoc />
    protected override string BackgroundServiceName => nameof(ResetCharacterTrackerQueueBackgroundService);

    public ResetCharacterTrackerQueueBackgroundService(
        ILogger<ResetCharacterTrackerQueueBackgroundService> logger,
        IServiceBusQueueListenerService queueListenerService)
        : base(logger, queueListenerService) { }
}
