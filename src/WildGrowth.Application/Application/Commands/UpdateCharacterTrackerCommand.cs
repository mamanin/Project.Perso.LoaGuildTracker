using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using WildGrowth.Application.Exceptions;
using WildGrowth.Application.Mappers;
using WildGrowth.Application.Models.Requests;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Application.Repositories.AppData;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Domain.Entities.AppData.Objects;

namespace WildGrowth.Application.Application.Commands;

/// <summary>
///     Command to update a character tracker.
/// </summary>
public class UpdateCharacterTrackerCommand : IRequest<TrackerItem>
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
public class UpdateCharacterTrackerCommandHandler : IRequestHandler<UpdateCharacterTrackerCommand, TrackerItem>
{
    private readonly ICharacterRepository _characterRepository;

    public UpdateCharacterTrackerCommandHandler(ICharacterRepository characterRepository)
    {
        _characterRepository = characterRepository;
    }

    /// <inheritdoc />
    public async Task<TrackerItem> Handle(UpdateCharacterTrackerCommand request, CancellationToken cancellationToken = default)
    {
        var character = await _characterRepository.GetEntityAsync(request.CharacterId, cancellationToken);

        if (character is null)
            throw new NotFoundException(nameof(Character), request.CharacterId);

        var item = request.Body
            .MapTo<TrackerItem>();

        character.UpdateTracker(item);

        return item;
    }
}
