using FluentValidation;
using WildGrowth.Application.Models.Requests.Abstractions;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Domain.Entities.Abstractions.Types;
using WildGrowth.Repositories.AppData;
using WildGrowth.Repositories.Tables;

namespace WildGrowth.Application.Queries;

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
        _userCharacterRepository = userCharacterRepository ?? throw new ArgumentNullException(nameof(userCharacterRepository));
        _characterRepository = characterRepository ?? throw new ArgumentNullException(nameof(characterRepository));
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
