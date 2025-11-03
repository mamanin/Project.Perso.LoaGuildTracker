using System.Text.Json.Serialization;
using FluentValidation;
using WildGrowth.Application.Commands.Abstractions.Objects;
using WildGrowth.BusinessEvents.Objects;

namespace WildGrowth.Application.Commands.Abstractions;

/// <summary>
///     Constant names for Discord commands.
/// </summary>
public static class DiscordCommandNames
{
    public const string RegisterDiscordServer = nameof(RegisterDiscordServer);
}

/// <summary>
///     Discord command base class.
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = nameof(EventName))]
[JsonDerivedType(
    typeof(RegisterDiscordServerToGuildCommand),
    typeDiscriminator: DiscordCommandNames.RegisterDiscordServer)
]
public abstract class DiscordCommand : IDiscordEnvelopeCommand<DiscordResult>
{
    /// <inheritdoc />
    public abstract string EventName { get; }

    // TODO: think about how to implement path injection for access options
    // Easier way would be to only get the userId and the guildId from the table and the rest (eventId ...) if possible send from the command directly by using disc message metadata
    /// <inheritdoc />
    public abstract AccessCommandOptions? AccessOption { get; }

    /// <inheritdoc />
    public DiscordCommandMetadata DiscordMetadata { get; init; }

    /// <inheritdoc />
    public UserCommandMetadata UserMetadata { get; init; }
}

/// <summary>
///     Validator for the <see cref="DiscordCommand"/>.
/// </summary>
public class DiscordCommandValidator : AbstractValidator<DiscordCommand>
{
    public DiscordCommandValidator(
        DiscordCommandMetadataValidator discordCommandMetadataValidator,
        UserCommandMetadataValidator userCommandMetadataValidator)
    {
        RuleFor(x => x.DiscordMetadata)
            .SetValidator(discordCommandMetadataValidator);

        RuleFor(x => x.UserMetadata)
            .SetValidator(userCommandMetadataValidator);
    }
}
