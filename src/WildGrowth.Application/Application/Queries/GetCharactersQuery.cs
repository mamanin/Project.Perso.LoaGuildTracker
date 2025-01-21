using FluentValidation;
using WildGrowth.Application.Models.Requests.Abstractions;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Application.Repositories.AppData;
using WildGrowth.Application.Repositories.Tables;
using WildGrowth.Application.Services;
using WildGrowth.Domain.Entities.Abstractions.Types;

namespace WildGrowth.Application.Application.Queries;

/// <summary>
///     Query to get the user characters
/// </summary>
public class GetCharactersQuery : InjectableObjectIdRequest, IQuery<IEnumerable<CharacterResponse>>;

/// <summary>
///     Validator for the <see cref="GetCharactersQuery"/>.
/// </summary>
public class GetCharactersQueryValidator : AbstractValidator<GetCharactersQuery>
{
    public GetCharactersQueryValidator(InjectableUserIdRequestValidator injectableUserIdRequestValidator)
    {
        RuleFor(x => x as InjectableObjectIdRequest)
            .SetValidator(injectableUserIdRequestValidator);
    }
}

/// <summary>
///     Handler for the <see cref="GetCharactersQuery"/>.
/// </summary>
public class GetCharactersQueryHandler : IQueryHandler<GetCharactersQuery, IEnumerable<CharacterResponse>>
{
    private readonly IUserCharacterRelationRepository _userCharacterRepository;
    private readonly ICharacterRepository _characterRepository;

    public GetCharactersQueryHandler(
        IUserCharacterRelationRepository userCharacterRepository,
        ICharacterRepository characterRepository)
    {
        _userCharacterRepository = userCharacterRepository;
        _characterRepository = characterRepository;
    }

    /// <inheritdoc />
    public async Task<IEnumerable<CharacterResponse>> HandleAsync(GetCharactersQuery query, CancellationToken cancellationToken = default)
    {
        var relations = await _userCharacterRepository.GetByUserIdAsync(query.ObjectId!.Value, cancellationToken);

        return relations.Length is not 0
            ? await _characterRepository.GetManyAsync<CharacterResponse>(
                relations.Select(x => $"{DocumentType.CharacterDocument}|{x.CharacterId}"), 
                cancellationToken)
            : [];
    }
}
