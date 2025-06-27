using FluentValidation;
using WildGrowth.Application.Models.Requests.Abstractions;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Core.Mediator;
using WildGrowth.Repositories.AppData;
using WildGrowth.Repositories.Tables;

namespace WildGrowth.Application.Queries;

/// <summary>
///     Query to get the tracker for a user.
/// </summary>
public class GetTrackerQuery : InjectableObjectIdRequest, IQuery<UserTrackerResponse>;

/// <summary>
///     Validator for the <see cref="GetTrackerQuery"/>.
/// </summary>
public class GetTrackerQueryValidator : AbstractValidator<GetTrackerQuery>
{
    public GetTrackerQueryValidator(
        InjectableUserIdRequestValidator injectableUserIdRequestValidator)
    {
        RuleFor(x => x as InjectableObjectIdRequest)
            .SetValidator(injectableUserIdRequestValidator);
    }
}

/// <summary>
///     Handler for the <see cref="GetTrackerQuery"/>.
/// </summary>
public class GetTrackerQueryHandler : IQueryHandler<GetTrackerQuery, UserTrackerResponse>
{
    private readonly IUserCharacterRelationRepository _userCharacterRelationRepository;
    private readonly ICharacterRepository _characterRepository;

    public GetTrackerQueryHandler(
        IUserCharacterRelationRepository userCharacterRelationRepository,
        ICharacterRepository characterRepository)
    {
        _userCharacterRelationRepository = userCharacterRelationRepository ?? throw new ArgumentNullException(nameof(userCharacterRelationRepository));
        _characterRepository = characterRepository ?? throw new ArgumentNullException(nameof(characterRepository));
    }

    /// <inheritdoc />
    public async Task<UserTrackerResponse> HandleAsync(GetTrackerQuery query, CancellationToken cancellationToken = default)
    {
        var charactersRelation = await _userCharacterRelationRepository
            .GetByUserIdAsync(query.UserId, cancellationToken);

        var charactersDetails = await _characterRepository.GetManyAsync<CharacterTrackerResponse>(
            charactersRelation.Select(x => x.CharacterId),
            cancellationToken
        );

        return UserTrackerResponse
            .Create(query.UserId)
            .RegisterCharacters(charactersRelation, charactersDetails);
    }
}
