using FluentValidation;
using WildGrowth.Application.Models.Exceptions;
using WildGrowth.Application.Models.Requests.Abstractions;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Core.Mediator;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Repositories.AppData;

namespace WildGrowth.Application.Queries;

/// <summary>
///     Query to get user characters preferences.
/// </summary>
public class GetUserCharactersPreferencesQuery : InjectableObjectIdRequest, IQuery<UserCharactersPreferencesResponse>;

/// <summary>
///     Validator for the <see cref="GetUserCharactersPreferencesQuery"/>.
/// </summary>
public class GetUserCharactersPreferencesQueryValidator : AbstractValidator<GetUserCharactersPreferencesQuery>
{
    public GetUserCharactersPreferencesQueryValidator(
        InjectableUserIdRequestValidator injectableUserIdRequestValidator)
    {
        RuleFor(x => x as InjectableObjectIdRequest)
            .SetValidator(injectableUserIdRequestValidator);
    }
}

/// <summary>
///     Handler for the <see cref="GetUserCharactersPreferencesQuery"/>.
/// </summary>
public class GetUserCharactersPreferencesQueryHandler : IQueryHandler<GetUserCharactersPreferencesQuery, UserCharactersPreferencesResponse>
{
    private readonly IUserPreferencesRepository _userPreferencesRepository;

    public GetUserCharactersPreferencesQueryHandler(IUserPreferencesRepository userPreferencesRepository)
    {
        _userPreferencesRepository = userPreferencesRepository ?? throw new ArgumentNullException(nameof(userPreferencesRepository));
    }

    /// <inheritdoc />
    public async Task<UserCharactersPreferencesResponse> HandleAsync(GetUserCharactersPreferencesQuery query, CancellationToken cancellationToken)
    {
        var result = await _userPreferencesRepository
            .GetAsync<UserCharactersPreferencesResponse>(query.UserId, cancellationToken);

        return result ?? throw new NotFoundException(nameof(UserPreferences), query.UserId);
    }
}
