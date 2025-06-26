using FluentValidation;
using Microsoft.Extensions.Logging;
using WildGrowth.Application.Commands.Abstractions;
using WildGrowth.BusinessEvents;
using WildGrowth.Constants;
using WildGrowth.Core.Mediator;
using WildGrowth.Core.Mediator.Models;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Repositories.AppData;

namespace WildGrowth.Application.Commands;

/// <summary>
///     Command to reset the <see cref="Character"/> tracker.
/// </summary>
public class ResetCharacterTrackerCommand : IQueueMessageCommand<Unit>, ICharacterTrackerResetEvent
{
    /// <inheritdoc />
    public string EventName => EventNames.CharacterTrackerReset;

    /// <inheritdoc />
    public Guid CharacterId { get; set; }
}

/// <summary>
///     Validator for the <see cref="ResetCharacterTrackerCommand"/>.
/// </summary>
public class ResetCharacterTrackerCommandValidator : AbstractValidator<ResetCharacterTrackerCommand>
{
    public ResetCharacterTrackerCommandValidator()
    {
        RuleFor(x => x.CharacterId)
            .NotEmpty();
    }
}

/// <summary>
///     Handler for the <see cref="ResetTrackersCommand"/>.
/// </summary>
public class ResetCharacterTrackerCommandHandler : ICommandHandler<ResetCharacterTrackerCommand, Unit>
{
    private readonly ICharacterRepository _characterRepository;

    public ResetCharacterTrackerCommandHandler(ICharacterRepository characterRepository)
    {
        _characterRepository = characterRepository ?? throw new ArgumentNullException(nameof(characterRepository));
    }

    /// <inheritdoc />
    public async Task<Unit> HandleAsync(ResetCharacterTrackerCommand command, CancellationToken cancellationToken = default)
    {
        var character = await _characterRepository
            .GetEntityAsync(command.CharacterId, cancellationToken);
        
        // TODO: Add logic to reset the character tracker.

        return Unit.Value;
    }
}
