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
public class CreateObjectCommand : InjectableObjectIdRequest, IRequest<UserResponse>;

/// <summary>
///     Validator for the <see cref="CreateObjectCommand" />.
/// </summary>
public class CreateUserCommandValidator : AbstractValidator<CreateObjectCommand>
{
    public CreateUserCommandValidator(
        InjectableUserIdRequestValidator injectableUserIdRequestValidator)
    {
        RuleFor(x => x as InjectableObjectIdRequest)
            .SetValidator(injectableUserIdRequestValidator);
    }
}

/// <summary>
///     Handler for the <see cref="CreateObjectCommand" />.
/// </summary>
public class CreateUserCommandHandler : IRequestHandler<CreateObjectCommand, UserResponse>
{
    private readonly IUserRepository _userRepository;

    public CreateUserCommandHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    /// <inheritdoc />
    public Task<UserResponse> Handle(CreateObjectCommand request, CancellationToken cancellationToken = default)
        => _userRepository.CreateAsync(
            User.Create(request.ObjectId!.Value),
            cancellationToken);
}
