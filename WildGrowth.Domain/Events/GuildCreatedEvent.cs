using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Domain.Events.Abstractions;

namespace WildGrowth.Domain.Events;

/// <summary>
///     Represents the event of a <see cref="Character"/> being created.
/// </summary>
public class GuildCreatedEvent : DomainEvent
{
    /// <summary>
    ///     Identifier of the guild.
    /// </summary>
    public Guid GuildId { get; set; }

    /// <summary>
    ///     Name of the guild.
    /// </summary>
    public required string GuildName { get; set; }
}
