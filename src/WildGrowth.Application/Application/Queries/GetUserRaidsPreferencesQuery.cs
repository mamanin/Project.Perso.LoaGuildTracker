using FluentValidation;
using WildGrowth.Application.Models.Exceptions;
using WildGrowth.Application.Models.Requests.Abstractions;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Core.Mediator;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Repositories.AppData;

namespace WildGrowth.Application.Queries;

/// <summary>
///     Query to get user raids preferences.
/// </summary>
public class GetUserRaidsPreferencesQuery : InjectableObjectIdRequest, IQuery<UserRaidsPreferencesResponse>;

/// <summary>
///     Validator for the <see cref="GetUserRaidsPreferencesQuery"/>.
/// </summary>
public class GetUserRaidsPreferencesQueryValidator : AbstractValidator<GetUserRaidsPreferencesQuery>
{
    public GetUserRaidsPreferencesQueryValidator(
        InjectableUserIdRequestValidator injectableUserIdRequestValidator)
    {
        RuleFor(x => x as InjectableObjectIdRequest)
            .SetValidator(injectableUserIdRequestValidator);
    }
}

/// <summary>
///     Handler for the <see cref="GetUserRaidsPreferencesQuery"/>.
/// </summary>
public class GetUserRaidsPreferencesQueryHandler : IQueryHandler<GetUserRaidsPreferencesQuery, UserRaidsPreferencesResponse>
{
    private readonly IUserPreferencesRepository _userPreferencesRepository;

    public GetUserRaidsPreferencesQueryHandler(IUserPreferencesRepository userPreferencesRepository)
    {
        _userPreferencesRepository = userPreferencesRepository ?? throw new ArgumentNullException(nameof(userPreferencesRepository));
    }

    /// <inheritdoc />
    public async Task<UserRaidsPreferencesResponse> HandleAsync(GetUserRaidsPreferencesQuery query, CancellationToken cancellationToken)
    {
        var result = await _userPreferencesRepository
            .GetAsync<UserRaidsPreferencesResponse>(query.UserId, cancellationToken);

        return result ?? throw new NotFoundException(nameof(UserPreferences), query.UserId);
    }
}
