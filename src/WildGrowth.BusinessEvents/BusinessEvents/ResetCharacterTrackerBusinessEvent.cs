using WildGrowth.BusinessEvents.Abstractions;
using WildGrowth.Constants;
using WildGrowth.Domain.Entities.AppData;

namespace WildGrowth.BusinessEvents;

/// <summary>
///     Event that is published to reset a <see cref="Character"/>'s tracker.
/// </summary>
public class ResetCharacterTrackerBusinessEvent : BusinessEvent
{
    /// <inheritdoc />
    public override string EventName => EventNames.ResetCharacterTracker;

    /// <summary>
    ///     Identifier of the character.
    /// </summary>
    public required Guid CharacterId { get; set; }
}
