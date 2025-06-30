using WildGrowth.BusinessEvents.Abstractions;
using WildGrowth.Constants;
using WildGrowth.Domain.Entities.AppData.Objects;

namespace WildGrowth.BusinessEvents;

public class GuildCharacterTrackerResetBusinessEvent : BusinessEvent
{
    /// <inheritdoc />
    public override string EventName => EventNames.GuildCharacterTrackerReset;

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
    ///     The updated tracker.
    /// </summary>
    public required ICollection<TrackerItem> Tracker { get; init; }
}
