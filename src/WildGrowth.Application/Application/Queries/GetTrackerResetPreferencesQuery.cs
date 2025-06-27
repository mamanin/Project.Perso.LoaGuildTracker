using FluentValidation;
using WildGrowth.Application.Models.Requests.Abstractions;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Core.Mediator;
using WildGrowth.Repositories.AppData;
using WildGrowth.Repositories.Tables;

namespace WildGrowth.Application.Queries;

/// <summary>
///     Query to get the tracker reset preferences for a user.
/// </summary>
public class GetTrackerResetPreferencesQuery : InjectableObjectIdRequest, IQuery<UserTrackerResponse>;

/// <summary>
///     Validator for the <see cref="GetTrackerResetPreferencesQuery"/>.
/// </summary>
public class GetTrackerResetPreferencesQueryValidator : AbstractValidator<GetTrackerResetPreferencesQuery>
{
    public GetTrackerResetPreferencesQueryValidator(
        InjectableUserIdRequestValidator injectableUserIdRequestValidator)
    {
        RuleFor(x => x as InjectableObjectIdRequest)
            .SetValidator(injectableUserIdRequestValidator);
    }
}

/// <summary>
///     Handler for the <see cref="GetTrackerResetPreferencesQuery"/>.
/// </summary>
public class GetTrackerResetPreferencesQueryHandler : IQueryHandler<GetTrackerResetPreferencesQuery, UserTrackerResponse>
{
    private readonly IUserCharacterRelationRepository _userCharacterRelationRepository;
    private readonly ICharacterRepository _characterRepository;

    public GetTrackerResetPreferencesQueryHandler(
        IUserCharacterRelationRepository userCharacterRelationRepository,
        ICharacterRepository characterRepository)
    {
        _userCharacterRelationRepository = userCharacterRelationRepository ?? throw new ArgumentNullException(nameof(userCharacterRelationRepository));
        _characterRepository = characterRepository ?? throw new ArgumentNullException(nameof(characterRepository));
    }

    /// <inheritdoc />
    public async Task<UserTrackerResponse> HandleAsync(GetTrackerResetPreferencesQuery query, CancellationToken cancellationToken = default)
    {
        var charactersRelation = await _userCharacterRelationRepository
            .GetByUserIdAsync(query.UserId, cancellationToken);

        var charactersDetails = await _characterRepository.GetManyAsync<CharacterResetTrackerResponse>(
            charactersRelation.Select(x => x.CharacterId),
            cancellationToken
        );

        return UserTrackerResponse
            .Create(query.UserId)
            .RegisterCharacters(charactersRelation, charactersDetails);
    }
}
