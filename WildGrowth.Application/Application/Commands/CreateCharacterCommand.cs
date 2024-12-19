using FluentValidation;
using MediatR;
using WildGrowth.Application.Models.Requests;
using WildGrowth.Application.Models.Requests.Abstractions;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Application.Repositories.AppData;
using WildGrowth.Domain.Entities.AppData;

namespace WildGrowth.Application.Application.Commands;

/// <summary>
///     Command to create a new character.
/// </summary>
public class CreateCharacterCommand : InjectableUserIdRequest, IRequest<CharacterResponse>
{
    public required CreateCharacterRequest Character { get; set; }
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
        RuleFor(x => x as InjectableUserIdRequest)
            .SetValidator(injectableUserIdRequestValidator);

        RuleFor(x => x.Character)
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
        => _characterRepository.CreateCharacterAsync(
            Character.Create(
                request.UserId!.Value,
                request.Character.Name,
                request.Character.ClassType,
                request.Character.ILvl),
            cancellationToken);
}
