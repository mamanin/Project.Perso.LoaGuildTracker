using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using WildGrowth.Application.Mappers;
using WildGrowth.Application.Models.Exceptions;
using WildGrowth.Application.Models.Requests;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Repositories.AppData;

namespace WildGrowth.Application.Commands;

/// <summary>
///     Command to update a character.
/// </summary>
public class UpdateCharacterCommand : IRequest<CharacterResponse>
{
    [FromRoute(Name = nameof(CharacterId))]
    public required Guid CharacterId { get; init; }

    [FromBody]
    public required UpdateCharacterRequest Body { get; init; }
}

/// <summary>
///     Validator for the <see cref="UpdateCharacterCommand" />.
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
///     Handler for the <see cref="UpdateCharacterCommand" />.
/// </summary>
public class UpdateCharacterCommandHandler : IRequestHandler<UpdateCharacterCommand, CharacterResponse>
{
    private readonly ICharacterRepository _characterRepository;

    public UpdateCharacterCommandHandler(ICharacterRepository characterRepository)
    {
        _characterRepository = characterRepository ?? throw new ArgumentNullException(nameof(characterRepository));
    }

    /// <inheritdoc />
    public async Task<CharacterResponse> Handle(UpdateCharacterCommand request, CancellationToken cancellationToken = default)
    {
        var character = await _characterRepository.GetEntityAsync(request.CharacterId, cancellationToken);

        if (character is null)
            throw new NotFoundException(nameof(Character), request.CharacterId);

        character.Update(request.Body.ILvl);

        return character
            .MapTo<CharacterResponse>();
    }
}
