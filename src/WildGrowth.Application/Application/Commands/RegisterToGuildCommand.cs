using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using WildGrowth.Application.Models.Exceptions;
using WildGrowth.Application.Models.Requests;
using WildGrowth.Application.Models.Requests.Abstractions;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Core.Mediator;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Domain.Entities.Tables;
using WildGrowth.Repositories.AppData;
using WildGrowth.Repositories.Tables;

namespace WildGrowth.Application.Commands;

/// <summary>
///     Command to register a user to a guild.
/// </summary>
public class RegisterToGuildCommand : InjectableClaimRequest, ICommand<GuildResponse>
{
    [FromBody]
    public required RegisterToGuildRequest Body { get; init; }
}

/// <summary>
///     Validator for the <see cref="RegisterToGuildCommand"/>.
/// </summary>
public class RegisterToGuildCommandValidator : AbstractValidator<RegisterToGuildCommand>
{
    public RegisterToGuildCommandValidator(
        InjectableClaimRequestValidator injectableClaimRequestValidator,
        RegisterToGuildRequestValidator registerToGuildRequestValidator)
    {
        RuleFor(x => x as InjectableClaimRequest)
            .SetValidator(injectableClaimRequestValidator);

        RuleFor(x => x.Body)
            .SetValidator(registerToGuildRequestValidator);
    }
}

/// <summary>
///     Handler for the <see cref="RegisterToGuildCommand"/>.
/// </summary>
public class RegisterToGuildCommandHandler : ICommandHandler<RegisterToGuildCommand, GuildResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IGuildRepository _guildRepository;
    private readonly IGuildSharedCodeRepository _guildSharedCodeRepository;
    private readonly IUserGuildRelationRepository _userGuildRelationRepository;

    public RegisterToGuildCommandHandler(
        IUserRepository userRepository,
        IGuildRepository guildRepository,
        IGuildSharedCodeRepository guildSharedCodeRepository,
        IUserGuildRelationRepository userGuildRelationRepository)
    {
        _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
        _guildRepository = guildRepository ?? throw new ArgumentNullException(nameof(guildRepository));
        _guildSharedCodeRepository = guildSharedCodeRepository ?? throw new ArgumentNullException(nameof(guildSharedCodeRepository));
        _userGuildRelationRepository = userGuildRelationRepository ?? throw new ArgumentNullException(nameof(userGuildRelationRepository));
    }

    /// <inheritdoc />
    public async Task<GuildResponse> HandleAsync(RegisterToGuildCommand command, CancellationToken cancellationToken = default)
    {
        var guildSharedCode = await _guildSharedCodeRepository
            .GetByCodeAsync(command.Body.SharedCode, cancellationToken);

        if (guildSharedCode is null)
            throw new NotFoundException(nameof(GuildSharedCode), command.Body.SharedCode);

        var relationExists = await _userGuildRelationRepository
            .ExistsAsync(command.UserId, guildSharedCode.GuildId, cancellationToken);

        if (relationExists)
            throw new ConflictException(nameof(UserGuildRelation), $"UserId: {command.UserId}, SharedCode: {command.Body.SharedCode}");

        var guild = await _guildRepository
            .GetAsync<GuildResponse>(guildSharedCode.GuildId, cancellationToken);

        if (guild is null)
            throw new NotFoundException(nameof(Guild), guildSharedCode.GuildId);

        var user = await _userRepository
            .GetEntityAsync(command.UserId, cancellationToken);

        if (user is null)
            throw new NotFoundException(nameof(User), command.UserId);

        _userGuildRelationRepository.Create(
            UserGuildRelation.Create(
                user.UserId,
                guild.Id,
                user.Pseudo,
                guild.Name,
                0)
        );

        return guild;
    }
}
