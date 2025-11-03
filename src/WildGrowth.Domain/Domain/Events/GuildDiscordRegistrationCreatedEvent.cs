using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Domain.Events.Abstractions;

namespace WildGrowth.Domain.Events;

/// <summary>
///     Event triggered when a <see cref="Guild"/> is registered to a Discord server.
/// </summary>
public class GuildDiscordRegistrationCreatedEvent : DomainEvent
{
    /// <summary>
    ///     Identifier of the guild.
    /// </summary>
    public required Guid GuildId { get; init; }

    /// <summary>
    ///     Identifier of the Discord server.
    /// </summary>
    public required string ServerId { get; init; }
}
