using FluentValidation;
using WildGrowth.AccessManagement.Models;
using WildGrowth.Application.Commands.Abstractions;
using WildGrowth.Application.Commands.Abstractions.Objects;
using WildGrowth.Application.Models.Exceptions;
using WildGrowth.BusinessEvents.Objects;
using WildGrowth.Constants;
using WildGrowth.Core.Mediator;
using WildGrowth.Repositories.AppData;

namespace WildGrowth.Application.Commands;

/// <summary>
///     Discord command to register a channel to a <see cref="Guid"/>.
/// </summary>
public class RegisterDiscordChannelToGuildCommand : DiscordCommand
{
    /// <inheritdoc />
    public override string EventName => DiscordCommandNames.RegisterDiscordChannel;

    /// <inheritdoc />
    public override AccessOptionsObject AccessOption
        => new()
        {
            Action = ActionType.Update,
            Permissions = [Permissions.GuildRegisterDiscordChannel],
            PathBuilder = relations => $"/wdg/guilds/{relations.GuildId}/register/discord-channel"
        };
}

/// <summary>
///     Validator for the <see cref="RegisterDiscordChannelToGuildCommand"/>.
/// </summary>
public class RegisterDiscordChannelToGuildCommandValidator : AbstractValidator<RegisterDiscordChannelToGuildCommand>
{
    public RegisterDiscordChannelToGuildCommandValidator(
        DiscordCommandValidator discordCommandValidator)
    {
        Include(discordCommandValidator);
    }
}

/// <summary>
///     Handler for the <see cref="RegisterDiscordChannelToGuildCommand"/>.
/// </summary>
public class RegisterDiscordChannelToGuildCommandHandler : ICommandHandler<RegisterDiscordChannelToGuildCommand, DiscordResult>
{
    private readonly IGuildRepository _guildRepository;

    public RegisterDiscordChannelToGuildCommandHandler(
        IGuildRepository guildRepository)
    {
        _guildRepository = guildRepository ?? throw new ArgumentNullException(nameof(guildRepository));
    }

    /// <inheritdoc />
    public async Task<DiscordResult> HandleAsync(RegisterDiscordChannelToGuildCommand command, CancellationToken cancellationToken = default)
    {
        var guild = await _guildRepository
            .GetEntityAsync(command.EntityRelations.GuildId, cancellationToken);

        if (guild is null)
            throw new DiscordException(DiscordErrorCodes.GuildNotFound);

        if (guild.DiscordRelation is null)
            throw new DiscordException(DiscordErrorCodes.ChannelRegistrationUnprocessable);

        guild.RegisterDiscordChannel(
            command.DiscordMetadata.ChannelId
        );

        return DiscordResult.Success(
            EventNames.DiscordChannelRegistrationCreated
        );
    }
}
