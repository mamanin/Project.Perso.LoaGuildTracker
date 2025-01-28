using WildGrowth.Domain.Domain.Entities.AppData;
using WildGrowth.Domain.Domain.Entities.AppData.Objects;
using WildGrowth.Domain.Domain.Events.Abstractions;

namespace WildGrowth.Domain.Domain.Events;

/// <summary>
///     Represents the event of a <see cref="Character"/> tracker being updated.
/// </summary>
public class CharacterTrackerUpdatedEvent : DomainEvent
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
    ///     The updated tracker item.
    /// </summary>
    public required TrackerItem TrackerItem { get; set; }
}
