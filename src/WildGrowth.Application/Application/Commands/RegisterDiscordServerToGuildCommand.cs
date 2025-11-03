using FluentValidation;
using WildGrowth.Application.Commands.Abstractions;
using WildGrowth.Application.Commands.Abstractions.Objects;
using WildGrowth.Application.Models.Exceptions;
using WildGrowth.Application.Models.Requests;
using WildGrowth.BusinessEvents.Objects;
using WildGrowth.BusinessEvents.Payloads;
using WildGrowth.Constants;
using WildGrowth.Core.Mediator;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Repositories.AppData;
using WildGrowth.Repositories.Tables;

namespace WildGrowth.Application.Commands;

/// <summary>
///     Discord command to register a server to a <see cref="Guid"/>.
/// </summary>
public class RegisterDiscordServerToGuildCommand : DiscordCommand
{
    /// <inheritdoc />
    public override string EventName => DiscordCommandNames.RegisterDiscordServer;

    /// <inheritdoc />
    /// <remarks>Access is checked in the handler.</remarks>
    public override AccessCommandOptions? AccessOption => null;

    /// <summary>
    ///     The payload of the event.
    /// </summary>
    public required RegisterServerRequest Payload { get; init; }
}

/// <summary>
///     Validator for the <see cref="RegisterDiscordServerToGuildCommand"/>.
/// </summary>
public class RegisterDiscordServerToGuildCommandValidator : AbstractValidator<RegisterDiscordServerToGuildCommand>
{
    public RegisterDiscordServerToGuildCommandValidator(
        DiscordCommandValidator discordCommandValidator,
        RegisterServerRequestValidator registerServerRequestValidator)
    {
        Include(discordCommandValidator);

        RuleFor(x => x.Payload)
            .SetValidator(registerServerRequestValidator);
    }
}

/// <summary>
///     Handler for the <see cref="RegisterDiscordServerToGuildCommand"/>.
/// </summary>
public class RegisterDiscordServerToGuildCommandHandler : ICommandHandler<RegisterDiscordServerToGuildCommand, DiscordResult>
{
    private readonly IEntityDiscordRelationRepository _entityDiscordRelationRepository;
    private readonly IGuildSharedCodeRepository _guildSharedCodeRepository;
    private readonly IGuildRepository _guildRepository;

    public RegisterDiscordServerToGuildCommandHandler(
        IEntityDiscordRelationRepository entityDiscordRelationRepository,
        IGuildSharedCodeRepository guildSharedCodeRepository,
        IGuildRepository guildRepository)
    {
        _entityDiscordRelationRepository = entityDiscordRelationRepository ?? throw new ArgumentNullException(nameof(entityDiscordRelationRepository));
        _guildSharedCodeRepository = guildSharedCodeRepository ?? throw new ArgumentNullException(nameof(guildSharedCodeRepository));
        _guildRepository = guildRepository ?? throw new ArgumentNullException(nameof(guildRepository));
    }

    /// <inheritdoc />
    public async Task<DiscordResult> HandleAsync(RegisterDiscordServerToGuildCommand command, CancellationToken cancellationToken = default)
    {
        var user = await _entityDiscordRelationRepository
            .GetAsync(nameof(User), command.UserMetadata.Name!, cancellationToken);

        if (user is null)
            return DiscordResult.Failure(DiscordErrorCodes.UnauthorizedAccess);

        var guildSharedCode = await _guildSharedCodeRepository
            .GetByCodeAsync(command.Payload.SharedCode, cancellationToken);

        if (guildSharedCode is null)
            return DiscordResult.Failure(DiscordErrorCodes.SharedCodeNotFound);

        var guild = await _guildRepository
            .GetEntityAsync(guildSharedCode.GuildId, cancellationToken);

        if (guild is null)
            throw new DiscordException(DiscordErrorCodes.GuildNotFound);

        if (guild.Owner != user.EntityId)
            return DiscordResult.Failure(DiscordErrorCodes.ForbiddenAccess);

        guild.RegisterDiscordServer(
            command.DiscordMetadata.ServerId,
            command.DiscordMetadata.ChannelId
        );

        return DiscordResult.Success(
            EventNames.DiscordServerRegistrationCreated,
            new DiscordServerRegistrationPayload
            {
                GuildName = guild.Name
            }
        );
    }
}
