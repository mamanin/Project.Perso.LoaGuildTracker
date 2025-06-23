using WildGrowth.BusinessEvents.Abstractions;
using WildGrowth.Constants;
using WildGrowth.Domain.Entities.AppData;

namespace WildGrowth.BusinessEvents;

/// <summary>
///     Event that is published during the reset of a <see cref="Character.Tracker"/>.
/// </summary>
public class CharacterTrackerResetBusinessEvent : BusinessEvent
{
    /// <inheritdoc />
    public override string EventName => EventNames.CharacterTrackerReset;

    /// <summary>
    ///     Identifier of the character.
    /// </summary>
    public required Guid CharacterId { get; set; }
}
