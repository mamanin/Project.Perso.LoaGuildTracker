using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using WildGrowth.Application.Models.Exceptions;
using WildGrowth.Application.Models.Requests;
using WildGrowth.Application.Models.Requests.Abstractions;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Core.Mediator;
using WildGrowth.Core.Mediator.Abstractions;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Extensions;
using WildGrowth.Providers;
using WildGrowth.Repositories.AppData;

namespace WildGrowth.Application.Commands;

/// <summary>
///     Command to create a guild.
/// </summary>
public class CreateGuildCommand : InjectableObjectIdRequest, ICommand<GuildResponse>
{
    [FromBody]
    public required CreateGuildRequest Body { get; init; }
}

/// <summary>
///     Validator for the <see cref="CreateGuildCommand" />.
/// </summary>
public class CreateGuildCommandValidator : AbstractValidator<CreateGuildCommand>
{
    public CreateGuildCommandValidator(
        InjectableUserIdRequestValidator injectableUserIdRequestValidator,
        CreateGuildRequestValidator guildValidator)
    {
        RuleFor(x => x as InjectableObjectIdRequest)
            .SetValidator(injectableUserIdRequestValidator);

        RuleFor(x => x.Body)
            .SetValidator(guildValidator);
    }
}

/// <summary>
///     Handler for the <see cref="CreateGuildCommand" />.
/// </summary>
public class CreateGuildCommandHandler : ICommandHandler<CreateGuildCommand, GuildResponse>
{
    private readonly IGuildRepository _guildRepository;
    private readonly IMapperProvider _mapperProvider;
    private readonly IUserRepository _userRepository;

    public CreateGuildCommandHandler(
        IMapperProvider mapperProvider,
        IUserRepository userRepository,
        IGuildRepository guildRepository)
    {
        _mapperProvider = mapperProvider ?? throw new ArgumentNullException(nameof(mapperProvider));
        _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
        _guildRepository = guildRepository ?? throw new ArgumentNullException(nameof(guildRepository));
    }

    /// <inheritdoc />
    public async Task<GuildResponse> HandleAsync(CreateGuildCommand command, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository
            .GetEntityAsync(command.UserId, cancellationToken);

        if (user is null)
            throw new NotFoundException(nameof(User), command.UserId);

        var guild = await _guildRepository.CreateAsync(
            Guild.Create(
                user.UserId,
                user.Pseudo,
                command.Body.Name),
            cancellationToken
        );

        return guild
            .MapTo<GuildResponse>(_mapperProvider);
    }
}
