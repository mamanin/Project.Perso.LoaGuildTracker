using WildGrowth.Domain.Domain.Entities.AppData;
using WildGrowth.Domain.Domain.Events.Abstractions;

namespace WildGrowth.Domain.Domain.Events;

/// <summary>
///     Represents the event of a <see cref="Character"/> being created.
/// </summary>
public class GuildCreatedEvent : DomainEvent
{
    /// <summary>
    ///     Identifier of the user.
    /// </summary>
    public required Guid UserId { get; init; }

    /// <summary>
    ///     Identifier of the guild.
    /// </summary>
    public required Guid GuildId { get; init; }

    /// <summary>
    ///     Pseudo of the user.
    /// </summary>
    public required string Pseudo { get; init; }

    /// <summary>
    ///     Name of the guild.
    /// </summary>
    public required string GuildName { get; init; }
}
