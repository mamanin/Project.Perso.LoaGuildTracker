using FluentValidation;
using MediatR;
using WildGrowth.Application.Mappers;
using WildGrowth.Application.Models.Requests;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Application.Repositories.AppData;
using WildGrowth.Domain.Entities.AppData;

namespace WildGrowth.Application.Application.Commands;

/// <summary>
///     Command to create a new character.
/// </summary>
public class CreateCharacterCommand : IRequest<CharacterResponse>
{
    public Guid UserId => Guid.NewGuid(); // TODO: Fix this
    public required CreateCharacterRequest Character { get; set; }
}

/// <summary>
///     Validator for the <see cref="CreateCharacterCommand"/>.
/// </summary>
public class CreateCharacterCommandValidator : AbstractValidator<CreateCharacterCommand>
{
    public CreateCharacterCommandValidator(CreateCharacterRequestValidator characterValidator)
    {
        // RuleFor(x => x.UserId.HasValue)
        //     .Equal(false);

        RuleFor(x => x.Character)
            .SetValidator(characterValidator);
    }
}

/// <summary>
///     Handler for the <see cref="CreateCharacterCommand"/>.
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
            request.Character.MapTo<Character>([request.UserId]), // TODO: Fix this
            cancellationToken);
}
