using FluentValidation;
using WildGrowth.Application.Models.Exceptions;
using WildGrowth.Application.Models.Requests.Abstractions;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Repositories.AppData;

namespace WildGrowth.Application.Queries;

/// <summary>
///     Query to get user preferences.
/// </summary>
public class GetUserPreferencesQuery : InjectableObjectIdRequest, IQuery<UserPreferencesResponse>;

/// <summary>
///     Validator for the <see cref="GetUserPreferencesQuery" />.
/// </summary>
public class GetUserPreferencesQueryValidator : AbstractValidator<GetUserPreferencesQuery>
{
    public GetUserPreferencesQueryValidator(
        InjectableUserIdRequestValidator injectableUserIdRequestValidator)
    {
        RuleFor(x => x as InjectableObjectIdRequest)
            .SetValidator(injectableUserIdRequestValidator);
    }
}

/// <summary>
///     Handler for the <see cref="GetUserPreferencesQuery" />.
/// </summary>
public class GetUserPreferencesQueryHandler : IQueryHandler<GetUserPreferencesQuery, UserPreferencesResponse>
{
    private readonly IUserPreferencesRepository _userPreferencesRepository;

    public GetUserPreferencesQueryHandler(IUserPreferencesRepository userPreferencesRepository)
    {
        _userPreferencesRepository = userPreferencesRepository;
    }

    /// <inheritdoc />
    public async Task<UserPreferencesResponse> HandleAsync(GetUserPreferencesQuery query, CancellationToken cancellationToken)
    {
        var result = await _userPreferencesRepository
            .GetAsync<UserPreferencesResponse>(query.UserId, cancellationToken);

        return result ?? throw new NotFoundException(nameof(UserPreferences), query.UserId);
    }
}
