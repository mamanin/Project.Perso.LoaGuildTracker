using WildGrowth.Application.Commands;
using WildGrowth.BackgroundServices.Abstractions;
using WildGrowth.Core.Mediator.Models;
using WildGrowth.Services.Abstractions;

namespace WildGrowth.BackgroundServices;

/// <summary>
///     Background service that listens to a service bus queue for <see cref="CharacterTrackerResetCommand"/> and processes them.
/// </summary>
public class CharacterTrackerResetQueueBackgroundService : ServiceBusQueueBackgroundService<CharacterTrackerResetCommand, Unit>
{
    /// <inheritdoc />
    protected override string BackgroundServiceName
        => nameof(CharacterTrackerResetQueueBackgroundService);
    
    public CharacterTrackerResetQueueBackgroundService(
        ILogger<CharacterTrackerResetQueueBackgroundService> logger,
        IServiceBusQueueListenerService queueListenerService)
        : base(logger, queueListenerService) { }
}
