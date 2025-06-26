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
public class CharacterTrackerResetCommand : IQueueMessageCommand<Unit>, ICharacterTrackerResetEvent
{
    /// <inheritdoc />
    public Guid CharacterId { get; set; }
}

/// <summary>
///     Handler for the <see cref="TrackersResetCommand"/>.
/// </summary>
public class CharacterTrackerResetCommandHandler : ICommandHandler<CharacterTrackerResetCommand, Unit>
{
    private readonly ILogger<CharacterTrackerResetCommandHandler> _logger;

    public CharacterTrackerResetCommandHandler(ILogger<CharacterTrackerResetCommandHandler> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc />
    public Task<Unit> HandleAsync(CharacterTrackerResetCommand command, CancellationToken cancellationToken = default)
    {
        _logger.LogCritical("Character tracker reset {CharacterId}", command.CharacterId);
        
        return Unit.Task;
    }
}
