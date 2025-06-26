using Microsoft.Extensions.Logging;
using WildGrowth.Application.Commands.Abstractions;
using WildGrowth.BusinessEvents;
using WildGrowth.Core.Mediator;
using WildGrowth.Core.Mediator.Models;
using WildGrowth.Domain.Entities.AppData;

namespace WildGrowth.Application.Commands;

/// <summary>
///     Command to reset the <see cref="Character"/> tracker.
/// </summary>
public class ResetCharacterTrackerCommand : IQueueMessageCommand<Unit>, ICharacterTrackerResetEvent
{
    /// <inheritdoc />
    public Guid CharacterId { get; set; }
}

/// <summary>
///     Handler for the <see cref="TrackersResetCommand"/>.
/// </summary>
public class ResetCharacterTrackerCommandHandler : ICommandHandler<ResetCharacterTrackerCommand, Unit>
{
    private readonly ILogger<ResetCharacterTrackerCommandHandler> _logger;

    public ResetCharacterTrackerCommandHandler(ILogger<ResetCharacterTrackerCommandHandler> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc />
    public Task<Unit> HandleAsync(ResetCharacterTrackerCommand command, CancellationToken cancellationToken = default)
    {
        _logger.LogCritical("Character tracker reset {CharacterId}", command.CharacterId);

        return Unit.Task;
    }
}
