using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using WildGrowth.Application.Models.Requests;
using WildGrowth.Application.Models.Requests.Abstractions;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Core.Mediator;
using WildGrowth.Core.Mediator.Abstractions;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Extensions;
using WildGrowth.Providers;
using WildGrowth.Repositories.AppData;

namespace WildGrowth.Application.Commands;

/// <summary>
///     Command to create a new character.
/// </summary>
public class CreateCharacterCommand : InjectableObjectIdRequest, ICommand<CharacterResponse>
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
public class CreateCharacterCommandHandler : ICommandHandler<CreateCharacterCommand, CharacterResponse>
{
    private readonly ICharacterRepository _characterRepository;
    private readonly IMapperProvider _mapperProvider;

    public CreateCharacterCommandHandler(
        IMapperProvider mapperProvider,
        ICharacterRepository characterRepository)
    {
        _mapperProvider = mapperProvider ?? throw new ArgumentNullException(nameof(mapperProvider));
        _characterRepository = characterRepository ?? throw new ArgumentNullException(nameof(characterRepository));
    }

    /// <inheritdoc />
    public async Task<CharacterResponse> HandleAsync(CreateCharacterCommand command, CancellationToken cancellationToken = default)
    {
        var character = await _characterRepository.CreateAsync(
            Character.Create(
                command.UserId,
                command.Body.Name,
                command.Body.ClassType,
                command.Body.ILvl
            ),
            cancellationToken
        );

        return character
            .MapTo<CharacterResponse>(_mapperProvider);
    }
}
