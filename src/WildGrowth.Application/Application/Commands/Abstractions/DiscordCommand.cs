using System.Text.Json.Serialization;
using WildGrowth.BusinessEvents.Objects;

namespace WildGrowth.Application.Commands.Abstractions;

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

    /// <inheritdoc />
    public DiscordMetadata DiscordMetadata { get; init; }

    /// <inheritdoc />
    public UserMetadata UserMetadata { get; init; }
}

/// <summary>
///     Constant names for Discord commands.
/// </summary>
public static class DiscordCommandNames
{
    public const string RegisterDiscordServer = nameof(RegisterDiscordServer);
}
