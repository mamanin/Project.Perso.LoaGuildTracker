using FluentValidation;
using WildGrowth.Application.Models.Requests.Abstractions;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Application.Repositories.AppData;
using WildGrowth.Application.Services;

namespace WildGrowth.Application.Application.Queries;

/// <summary>
///     Query to get a quild
/// </summary>
public class GetObjectQuery : InjectableObjectIdRequest, IQuery<UserResponse>;

/// <summary>
///     Validator for the <see cref="GetObjectQuery"/>.
/// </summary>
public class GetUserQueryValidator : AbstractValidator<GetObjectQuery>
{
    public GetUserQueryValidator(InjectableUserIdRequestValidator injectableUserIdRequestValidator)
    {
        RuleFor(x => x as InjectableObjectIdRequest)
            .SetValidator(injectableUserIdRequestValidator);
    }
}

/// <summary>
///     Handler for the <see cref="GetObjectQuery"/>.
/// </summary>
public class GetUserQueryHandler : IQueryHandler<GetObjectQuery, UserResponse>
{
    private readonly IUserRepository _userRepository;
    
    public GetUserQueryHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    /// <inheritdoc />
    public Task<UserResponse> HandleAsync(GetObjectQuery query, CancellationToken cancellationToken = default)
        => _userRepository.GetAsync(query.ObjectId!.Value, cancellationToken);
}
