using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using WildGrowth.Application.Commands.Abstractions;
using WildGrowth.Application.Models.Exceptions;
using WildGrowth.Application.Models.Requests;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Core.Mapper;
using WildGrowth.Core.Mapper.Extensions;
using WildGrowth.Core.Mediator;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Repositories.AppData;

namespace WildGrowth.Application.Commands;

/// <summary>
///     Command to update a character.
/// </summary>
public class UpdateCharacterCommand : IEntityAuditTrailCommand<CharacterResponse>
{
    /// <inheritdoc />
    public string EntityType => nameof(Character);

    /// <inheritdoc />
    public Guid EntityId => CharacterId;

    [FromRoute(Name = nameof(CharacterId))]
    public required Guid CharacterId { get; init; }

    [FromBody]
    public required UpdateCharacterRequest Body { get; init; }
}

/// <summary>
///     Validator for the <see cref="UpdateCharacterCommand"/>.
/// </summary>
public class UpdateCharacterCommandValidator : AbstractValidator<UpdateCharacterCommand>
{
    public UpdateCharacterCommandValidator(UpdateCharacterRequestValidator updateCharacterRequestValidator)
    {
        RuleFor(x => x.CharacterId)
            .NotNull()
            .NotEmpty();

        RuleFor(x => x.Body)
            .SetValidator(updateCharacterRequestValidator);
    }
}

/// <summary>
///     Handler for the <see cref="UpdateCharacterCommand"/>.
/// </summary>
public class UpdateCharacterCommandHandler : ICommandHandler<UpdateCharacterCommand, CharacterResponse>
{
    private readonly ICharacterRepository _characterRepository;
    private readonly IMapperProvider _mapperProvider;

    public UpdateCharacterCommandHandler(
        ICharacterRepository characterRepository,
        IMapperProvider mapperProvider)
    {
        _characterRepository = characterRepository ?? throw new ArgumentNullException(nameof(characterRepository));
        _mapperProvider = mapperProvider ?? throw new ArgumentNullException(nameof(mapperProvider));
    }

    /// <inheritdoc />
    public async Task<CharacterResponse> HandleAsync(UpdateCharacterCommand command, CancellationToken cancellationToken = default)
    {
        var character = await _characterRepository
            .GetEntityAsync(command.CharacterId, cancellationToken);

        if (character is null)
            throw new NotFoundException(nameof(Character), command.CharacterId);

        character.Update(command.Body.ILvl);

        return character
            .MapTo<CharacterResponse>(_mapperProvider);
    }
}
