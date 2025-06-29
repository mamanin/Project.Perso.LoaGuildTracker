using FluentValidation;
using WildGrowth.Application.Commands.Abstractions;
using WildGrowth.Application.Models.Requests.Abstractions;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Core.Mapper;
using WildGrowth.Core.Mapper.Extensions;
using WildGrowth.Core.Mediator;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Repositories.AppData;

namespace WildGrowth.Application.Commands;

/// <summary>
///     Command to get or create a user.
/// </summary>
public class GetOrCreateUserCommand : InjectableUserIdRequest, IEntityAuditTrailCommand<UserResponse>
{
    /// <inheritdoc />
    public override bool RetrievePseudo => true;

    /// <inheritdoc />
    public string EntityType => nameof(User);

    /// <inheritdoc />
    public Guid EntityId => UserId;
}

/// <summary>
///     Validator for the <see cref="GetOrCreateUserCommand"/>.
/// </summary>
public class GetOrCreateUserCommandValidator : AbstractValidator<GetOrCreateUserCommand>
{
    public GetOrCreateUserCommandValidator(
        InjectableUserIdRequestValidator injectableUserIdRequestValidator)
    {
        RuleFor(x => x as InjectableUserIdRequest)
            .SetValidator(injectableUserIdRequestValidator);
    }
}

/// <summary>
///     Handler for the <see cref="GetOrCreateUserCommand"/>.
/// </summary>
public class GetOrCreateUserCommandHandler : ICommandHandler<GetOrCreateUserCommand, UserResponse>
{
    private readonly IMapperProvider _mapperProvider;
    private readonly IUserRepository _userRepository;

    public GetOrCreateUserCommandHandler(
        IMapperProvider mapperProvider,
        IUserRepository userRepository)
    {
        _mapperProvider = mapperProvider ?? throw new ArgumentNullException(nameof(mapperProvider));
        _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
    }

    /// <inheritdoc />
    public async Task<UserResponse> HandleAsync(GetOrCreateUserCommand command, CancellationToken cancellationToken = default)
    {
        var result = await _userRepository
            .GetAsync<UserResponse>(command.UserId, cancellationToken);

        if (result is not null)
            return result;

        var user = await _userRepository.CreateAsync(
            User.Create(command.UserId, command.Pseudo),
            cancellationToken
        );

        return user
            .MapTo<UserResponse>(_mapperProvider);
    }
}
