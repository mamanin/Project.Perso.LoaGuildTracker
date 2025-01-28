using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using WildGrowth.Application.Application.Mappers;
using WildGrowth.Application.Application.Models.Exceptions;
using WildGrowth.Application.Application.Models.Requests;
using WildGrowth.Application.Repositories.AppData;
using WildGrowth.Domain.Domain.Entities.AppData;
using WildGrowth.Domain.Domain.Entities.AppData.Objects;

namespace WildGrowth.Application.Application.Commands;

/// <summary>
///     Command to update a character tracker.
/// </summary>
public class UpdateCharacterTrackerCommand : IRequest<Unit>
{
    [FromRoute(Name = nameof(CharacterId))]
    public required Guid CharacterId { get; init; }

    [FromBody]
    public required UpdateCharacterTrackerRequest Body { get; init; }
}

/// <summary>
///     Validator for the <see cref="UpdateCharacterTrackerCommand" />.
/// </summary>
public class UpdateCharacterTrackerCommandValidator : AbstractValidator<UpdateCharacterTrackerCommand>
{
    public UpdateCharacterTrackerCommandValidator(UpdateCharacterTrackerRequestValidator updateCharacterTrackerRequestValidator)
    {
        RuleFor(x => x.CharacterId)
            .NotNull()
            .NotEmpty();

        RuleFor(x => x.Body)
            .SetValidator(updateCharacterTrackerRequestValidator);
    }
}

/// <summary>
///     Handler for the <see cref="UpdateCharacterTrackerCommand" />.
/// </summary>
public class UpdateCharacterTrackerCommandHandler : IRequestHandler<UpdateCharacterTrackerCommand, Unit>
{
    private readonly ICharacterRepository _characterRepository;

    public UpdateCharacterTrackerCommandHandler(ICharacterRepository characterRepository)
    {
        _characterRepository = characterRepository;
    }

    /// <inheritdoc />
    public async Task<Unit> Handle(UpdateCharacterTrackerCommand request, CancellationToken cancellationToken = default)
    {
        var character = await _characterRepository.GetEntityAsync(request.CharacterId, cancellationToken);

        if (character is null)
            throw new NotFoundException(nameof(Character), request.CharacterId);

        character.UpdateTracker(request.Body.MapTo<TrackerItem>());

        return Unit.Value;
    }
}
