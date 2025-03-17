using FluentValidation;
using MediatR;
using WildGrowth.Application.Models.Requests.Abstractions;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Repositories.AppData;

namespace WildGrowth.Application.Commands;

/// <summary>
///     Command to get or create a user.
/// </summary>
public class GetOrCreateUserCommand : InjectableObjectIdRequest, IRequest<UserResponse>;

/// <summary>
///     Validator for the <see cref="GetOrCreateUserCommand" />.
/// </summary>
public class GetOrCreateUserCommandValidator : AbstractValidator<GetOrCreateUserCommand>
{
    public GetOrCreateUserCommandValidator(
        InjectableUserIdRequestValidator injectableUserIdRequestValidator)
    {
        RuleFor(x => x as InjectableObjectIdRequest)
            .SetValidator(injectableUserIdRequestValidator);
    }
}

/// <summary>
///     Handler for the <see cref="GetOrCreateUserCommand" />.
/// </summary>
public class GetOrCreateUserCommandHandler : IRequestHandler<GetOrCreateUserCommand, UserResponse>
{
    private readonly IUserRepository _userRepository;

    public GetOrCreateUserCommandHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
    }

    /// <inheritdoc />
    public async Task<UserResponse> Handle(GetOrCreateUserCommand request, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository
            .GetAsync(request.ObjectId!.Value, cancellationToken);

        if (user is not null)
            return user;

        return await _userRepository.CreateAsync(
            User.Create(request.ObjectId!.Value),
            cancellationToken
        );
    }
}
