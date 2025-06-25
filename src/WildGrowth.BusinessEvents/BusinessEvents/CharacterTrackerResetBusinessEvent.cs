using WildGrowth.BusinessEvents.Abstractions;
using WildGrowth.Constants;
using WildGrowth.Domain.Entities.AppData;

namespace WildGrowth.BusinessEvents;

/// <summary>
///     Event that is published during the reset of a <see cref="Character.Tracker"/>.
/// </summary>
public interface ICharacterTrackerResetEvent
{
    /// <summary>
    ///     Identifier of the character.
    /// </summary>
    Guid CharacterId { get; set; }
}

/// <inheritdoc cref="ICharacterTrackerResetEvent" />
public class CharacterTrackerResetBusinessEvent : BusinessEvent, ICharacterTrackerResetEvent
{
    /// <inheritdoc />
    public override string EventName => EventNames.CharacterTrackerReset;

    /// <inheritdoc />
    public required Guid CharacterId { get; set; }
}
