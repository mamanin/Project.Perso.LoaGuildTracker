using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Domain.Events.Abstractions;

namespace WildGrowth.Domain.Events;

/// <summary>
///     Represents the event of a <see cref="Character"/> being created.
/// </summary>
public class CharacterCreatedEvent : DomainEvent
{
    /// <summary>
    ///     Identifier of the user.
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    ///     Identifier of the character.
    /// </summary>
    public Guid CharacterId { get; set; }

    /// <summary>
    ///     Name of the character.
    /// </summary>
    public required string CharacterName { get; set; }
}
