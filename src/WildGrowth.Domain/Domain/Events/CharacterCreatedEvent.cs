using WildGrowth.Domain.Domain.Entities.AppData;
using WildGrowth.Domain.Domain.Events.Abstractions;

namespace WildGrowth.Domain.Domain.Events;

/// <summary>
///     Represents the event of a <see cref="Character"/> being created.
/// </summary>
public class CharacterCreatedEvent : DomainEvent
{
    /// <summary>
    ///     Identifier of the user.
    /// </summary>
    public required Guid UserId { get; init; }

    /// <summary>
    ///     Identifier of the character.
    /// </summary>
    public required Guid CharacterId { get; init; }

    /// <summary>
    ///     Name of the character.
    /// </summary>
    public required string CharacterName { get; init; }
}
