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
    public const string RegisterDiscordChannel = nameof(RegisterDiscordChannel);
}

/// <summary>
///     Discord command base class.
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = nameof(EventName))]
[JsonDerivedType(
    typeof(RegisterDiscordServerToGuildCommand),
    typeDiscriminator: DiscordCommandNames.RegisterDiscordServer)
]
[JsonDerivedType(
    typeof(RegisterDiscordChannelToGuildCommand),
    typeDiscriminator: DiscordCommandNames.RegisterDiscordChannel)
]
public abstract class DiscordCommand : IDiscordEnvelopeCommand<DiscordResult>
{
    /// <inheritdoc />
    public abstract string EventName { get; }

    /// <inheritdoc />
    public abstract AccessOptionsObject AccessOption { get; }

    /// <inheritdoc />
    public DiscordMetadataObject DiscordMetadata { get; init; }

    /// <inheritdoc />
    public UserMetadataObject UserMetadata { get; init; }

    /// <inheritdoc />
    public virtual EntityRelationsObject EntityRelations { get; init; } = new();
}

/// <summary>
///     Validator for the <see cref="DiscordCommand"/>.
/// </summary>
public class DiscordCommandValidator : AbstractValidator<DiscordCommand>
{
    public DiscordCommandValidator(
        DiscordMetadataObjectValidator discordMetadataObjectValidator,
        UserMetadataObjectValidator userMetadataObjectValidator,
        EntityRelationsObjectValidator entityRelationsObjectValidator)
    {
        RuleFor(x => x.DiscordMetadata)
            .SetValidator(discordMetadataObjectValidator);

        RuleFor(x => x.UserMetadata)
            .SetValidator(userMetadataObjectValidator);

        RuleFor(x => x.EntityRelations)
            .SetValidator(entityRelationsObjectValidator);
    }
}
