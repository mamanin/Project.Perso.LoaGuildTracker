using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using WildGrowth.Application.Application.Mappers;
using WildGrowth.Application.Application.Models.Exceptions;
using WildGrowth.Application.Application.Models.Requests;
using WildGrowth.Application.Application.Models.Responses;
using WildGrowth.Application.Repositories.AppData;
using WildGrowth.Domain.Domain.Entities.AppData;

namespace WildGrowth.Application.Application.Commands;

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
        _characterRepository = characterRepository;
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
