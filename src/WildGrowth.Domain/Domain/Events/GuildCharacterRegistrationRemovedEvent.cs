using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Domain.Events.Abstractions;

namespace WildGrowth.Domain.Events;

/// <summary>
///     Represents the event of a <see cref="Character"/> being un-registered to a <see cref="Guild"/>.
/// </summary>
public class GuildCharacterRegistrationRemovedEvent : DomainEvent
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
    ///     Identifier of the character.
    /// </summary>
    public required Guid CharacterId { get; init; }
}
