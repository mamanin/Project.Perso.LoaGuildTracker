using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using WildGrowth.Application.Mappers;
using WildGrowth.Application.Models.Requests;
using WildGrowth.Application.Models.Requests.Abstractions;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Extensions;
using WildGrowth.Providers;
using WildGrowth.Repositories.AppData;

namespace WildGrowth.Application.Commands;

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
    private readonly IMapperProvider _mapperProvider;
    private readonly ICharacterRepository _characterRepository;

    public CreateCharacterCommandHandler(
        IMapperProvider mapperProvider,
        ICharacterRepository characterRepository)
    {
        _mapperProvider = mapperProvider ?? throw new ArgumentNullException(nameof(mapperProvider));
        _characterRepository = characterRepository ?? throw new ArgumentNullException(nameof(characterRepository));
    }

    /// <inheritdoc />
    public async Task<CharacterResponse> Handle(CreateCharacterCommand request, CancellationToken cancellationToken = default)
    {
        var character = await _characterRepository.CreateAsync(
            Character.Create(
                request.UserId,
                request.Body.Name,
                request.Body.ClassType,
                request.Body.ILvl),
            cancellationToken
        );

        return character
            .MapTo<CharacterResponse>(_mapperProvider);
    }
}
