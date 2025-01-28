using WildGrowth.BusinessEvents.BusinessEvents.Abstractions;
using WildGrowth.BusinessEvents.Constants;
using WildGrowth.Domain.Domain.Entities.AppData;
using WildGrowth.Domain.Domain.Entities.AppData.Objects;

namespace WildGrowth.BusinessEvents.BusinessEvents;

/// <summary>
///     Event that is published when a <see cref="Character.Tracker"/> is updated.
/// </summary>
public class GuildCharacterTrackerUpdatedEvent : BusinessEvent
{
    /// <inheritdoc />
    public override string EventName { get; protected set; } = EventNames.CharacterTrackerUpdated;
    
    /// <summary>
    ///     Identifier of the user.
    /// </summary>
    public required Guid UserId { get; set; }
    
    /// <summary>
    ///     Identifier of the guild.
    /// </summary>
    public required Guid GuildId { get; set; }
    
    /// <summary>
    ///     Identifier of the character.
    /// </summary>
    public required Guid CharacterId { get; set; }
    
    /// <summary>
    ///     Updated tracker item.
    /// </summary>
    public required TrackerItem TrackerItem { get; set; }
}
