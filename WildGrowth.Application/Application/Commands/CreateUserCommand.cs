using FluentValidation;
using MediatR;
using WildGrowth.Application.Models.Requests.Abstractions;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Application.Repositories.AppData;
using WildGrowth.Domain.Entities.AppData;

namespace WildGrowth.Application.Application.Commands;

/// <summary>
///     Command to update a guild.
/// </summary>
public class CreateUserCommand : InjectableUserIdRequest, IRequest<UserResponse>;

/// <summary>
///     Validator for the <see cref="CreateUserCommand" />.
/// </summary>
public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator(
        InjectableUserIdRequestValidator injectableUserIdRequestValidator)
    {
        RuleFor(x => x as InjectableUserIdRequest)
            .SetValidator(injectableUserIdRequestValidator);
    }
}

/// <summary>
///     Handler for the <see cref="CreateUserCommand" />.
/// </summary>
public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, UserResponse>
{
    private readonly IUserRepository _userRepository;

    public CreateUserCommandHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    /// <inheritdoc />
    public Task<UserResponse> Handle(CreateUserCommand request, CancellationToken cancellationToken = default)
        => _userRepository.CreateAsync(
            User.Create(request.UserId!.Value),
            cancellationToken);
}
