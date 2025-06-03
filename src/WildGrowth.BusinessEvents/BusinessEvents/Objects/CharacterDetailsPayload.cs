using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Domain.Entities.AppData.Objects;

namespace WildGrowth.BusinessEvents.Objects;

/// <summary>
///     Payload for <see cref="Character" /> details.
/// </summary>
public class CharacterDetailsPayload
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }
    public required string ClassType { get; init; }
    public required string ILvl { get; init; }
    public required IEnumerable<TrackerItem> Tracker { get; init; } = [];
}
