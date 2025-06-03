using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using WildGrowth.Application.Models.Exceptions;
using WildGrowth.Application.Models.Requests;
using WildGrowth.Application.Models.Requests.Abstractions;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Core.Mediator;
using WildGrowth.Core.Mediator.Abstractions;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Domain.Entities.Tables;
using WildGrowth.Extensions;
using WildGrowth.Providers;
using WildGrowth.Repositories.AppData;
using WildGrowth.Repositories.Tables;

namespace WildGrowth.Application.Commands;

/// <summary>
///     Command to register a user to a guild.
/// </summary>
public class RegisterToGuildCommand : InjectableObjectIdRequest, ICommand<GuildResponse>
{
    [FromBody]
    public required RegisterToGuildRequest Body { get; init; }
}

/// <summary>
///     Validator for the <see cref="RegisterToGuildCommand" />.
/// </summary>
public class RegisterToGuildCommandValidator : AbstractValidator<RegisterToGuildCommand>
{
    public RegisterToGuildCommandValidator(
        InjectableUserIdRequestValidator injectableUserIdRequestValidator,
        RegisterToGuildRequestValidator registerToGuildRequestValidator)
    {
        RuleFor(x => x as InjectableObjectIdRequest)
            .SetValidator(injectableUserIdRequestValidator);

        RuleFor(x => x.Body)
            .SetValidator(registerToGuildRequestValidator);
    }
}

/// <summary>
///     Handler for the <see cref="RegisterToGuildCommand" />.
/// </summary>
public class RegisterToGuildCommandHandler : ICommandHandler<RegisterToGuildCommand, GuildResponse>
{
    private readonly IGuildSharedCodeRepository _guildSharedCodeRepository;
    private readonly IMapperProvider _mapperProvider;
    private readonly IUserGuildRelationRepository _userGuildRelationRepository;
    private readonly IUserRepository _userRepository;

    public RegisterToGuildCommandHandler(
        IGuildSharedCodeRepository guildSharedCodeRepository,
        IUserRepository userRepository,
        IUserGuildRelationRepository userGuildRelationRepository,
        IMapperProvider mapperProvider)
    {
        _guildSharedCodeRepository = guildSharedCodeRepository ?? throw new ArgumentNullException(nameof(guildSharedCodeRepository));
        _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
        _userGuildRelationRepository = userGuildRelationRepository ?? throw new ArgumentNullException(nameof(userGuildRelationRepository));
        _mapperProvider = mapperProvider ?? throw new ArgumentNullException(nameof(mapperProvider));
    }

    /// <inheritdoc />
    public async Task<GuildResponse> HandleAsync(RegisterToGuildCommand command, CancellationToken cancellationToken = default)
    {
        var guild = await _guildSharedCodeRepository
            .GetByCodeAsync(command.Body.SharedCode, cancellationToken);

        if (guild is null)
            throw new NotFoundException($"Unable to find a {nameof(Guild)} with the code {command.Body.SharedCode}");

        var user = await _userRepository
            .GetEntityAsync(command.UserId, cancellationToken);

        if (user is null)
            throw new NotFoundException(nameof(User), command.UserId);

        _userGuildRelationRepository.Create(
            UserGuildRelation.Create(
                user.UserId,
                guild.GuildId,
                user.Pseudo,
                guild.GuildName,
                0)
        );

        return guild
            .MapTo<GuildResponse>(_mapperProvider);
    }
}
