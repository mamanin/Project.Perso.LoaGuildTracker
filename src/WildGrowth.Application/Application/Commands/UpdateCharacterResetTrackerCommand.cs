using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using WildGrowth.Application.Commands.Abstractions;
using WildGrowth.Application.Models.Exceptions;
using WildGrowth.Application.Models.Requests;
using WildGrowth.Core.Mapper;
using WildGrowth.Core.Mapper.Extensions;
using WildGrowth.Core.Mediator;
using WildGrowth.Core.Mediator.Models;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Domain.Entities.AppData.Objects;
using WildGrowth.Repositories.AppData;

namespace WildGrowth.Application.Commands;

/// <summary>
///     Command to update a character's reset tracker.
/// </summary>
public class UpdateCharacterResetTrackerCommand : IEntityAuditTrailCommand<Unit>
{
    /// <inheritdoc />
    public string EntityType => nameof(Character);

    /// <inheritdoc />
    public Guid EntityId => CharacterId;

    [FromRoute(Name = nameof(CharacterId))]
    public required Guid CharacterId { get; init; }

    [FromBody]
    public required UpdateCharacterTrackerRequest Body { get; init; }
}

/// <summary>
///     Validator for the <see cref="UpdateCharacterResetTrackerCommand"/>.
/// </summary>
public class UpdateCharacterResetTrackerCommandValidator : AbstractValidator<UpdateCharacterResetTrackerCommand>
{
    public UpdateCharacterResetTrackerCommandValidator(UpdateCharacterTrackerRequestValidator updateCharacterTrackerRequestValidator)
    {
        RuleFor(x => x.CharacterId)
            .NotNull()
            .NotEmpty();

        RuleFor(x => x.Body)
            .SetValidator(updateCharacterTrackerRequestValidator);
    }
}

/// <summary>
///     Handler for the <see cref="UpdateCharacterResetTrackerCommand"/>.
/// </summary>
public class UpdateCharacterResetTrackerCommandHandler : ICommandHandler<UpdateCharacterResetTrackerCommand, Unit>
{
    private readonly ICharacterRepository _characterRepository;
    private readonly IMapperProvider _mapperProvider;

    public UpdateCharacterResetTrackerCommandHandler(
        ICharacterRepository characterRepository,
        IMapperProvider mapperProvider)
    {
        _characterRepository = characterRepository ?? throw new ArgumentNullException(nameof(characterRepository));
        _mapperProvider = mapperProvider ?? throw new ArgumentNullException(nameof(mapperProvider));
    }

    /// <inheritdoc />
    public async Task<Unit> HandleAsync(UpdateCharacterResetTrackerCommand command, CancellationToken cancellationToken = default)
    {
        var character = await _characterRepository
            .GetEntityAsync(command.CharacterId, cancellationToken);

        if (character is null)
            throw new NotFoundException(nameof(Character), command.CharacterId);

        character.UpdatePreferencesResetTracker(
            command.Body.MapTo<TrackerItem>(_mapperProvider)
        );

        return Unit.Value;
    }
}
