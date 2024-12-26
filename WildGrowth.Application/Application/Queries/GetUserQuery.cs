using FluentValidation;
using WildGrowth.Application.Models.Requests.Abstractions;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Application.Repositories.AppData;
using WildGrowth.Application.Services;

namespace WildGrowth.Application.Application.Queries;

/// <summary>
///     Query to get a quild
/// </summary>
public class GetUserQuery : InjectableUserIdRequest, IQuery<UserResponse>;

/// <summary>
///     Validator for the <see cref="GetUserQuery"/>.
/// </summary>
public class GetUserQueryValidator : AbstractValidator<GetUserQuery>
{
    public GetUserQueryValidator(InjectableUserIdRequestValidator injectableUserIdRequestValidator)
    {
        RuleFor(x => x as InjectableUserIdRequest)
            .SetValidator(injectableUserIdRequestValidator);
    }
}

/// <summary>
///     Handler for the <see cref="GetUserQuery"/>.
/// </summary>
public class GetUserQueryHandler : IQueryHandler<GetUserQuery, UserResponse>
{
    private readonly IUserRepository _userRepository;
    
    public GetUserQueryHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    /// <inheritdoc />
    public Task<UserResponse> HandleAsync(GetUserQuery query, CancellationToken cancellationToken = default)
        => _userRepository.GetAsync(query.UserId!.Value, cancellationToken);
}
