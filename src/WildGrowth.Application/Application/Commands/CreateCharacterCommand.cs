using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using WildGrowth.Application.Application.Models.Requests;
using WildGrowth.Application.Application.Models.Requests.Abstractions;
using WildGrowth.Application.Application.Models.Responses;
using WildGrowth.Application.Repositories.AppData;
using WildGrowth.Domain.Domain.Entities.AppData;

namespace WildGrowth.Application.Application.Commands;

/// <summary>
///     Command to create a new character.
/// </summary>
public class CreateCharacterCommand : InjectableObjectIdRequest, IRequest<CharacterResponse>
{
    [FromBody]
    public required CreateCharacterRequest Body { get; init; }
}

/// <summary>
///     Validator for the <see cref="CreateCharacterCommand" />.
/// </summary>
public class CreateCharacterCommandValidator : AbstractValidator<CreateCharacterCommand>
{
    public CreateCharacterCommandValidator(
        InjectableUserIdRequestValidator injectableUserIdRequestValidator,
        CreateCharacterRequestValidator characterValidator)
    {
        RuleFor(x => x as InjectableObjectIdRequest)
            .SetValidator(injectableUserIdRequestValidator);

        RuleFor(x => x.Body)
            .SetValidator(characterValidator);
    }
}

/// <summary>
///     Handler for the <see cref="CreateCharacterCommand" />.
/// </summary>
public class CreateCharacterCommandHandler : IRequestHandler<CreateCharacterCommand, CharacterResponse>
{
    private readonly ICharacterRepository _characterRepository;

    public CreateCharacterCommandHandler(ICharacterRepository characterRepository)
    {
        _characterRepository = characterRepository;
    }

    /// <inheritdoc />
    public Task<CharacterResponse> Handle(CreateCharacterCommand request, CancellationToken cancellationToken = default)
        => _characterRepository.CreateAsync(
            Character.Create(
                request.ObjectId!.Value,
                request.Body.Name,
                request.Body.ClassType,
                request.Body.ILvl),
            cancellationToken);
}
