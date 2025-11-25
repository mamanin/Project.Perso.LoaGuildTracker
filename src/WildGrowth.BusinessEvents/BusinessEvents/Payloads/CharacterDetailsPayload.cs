using WildGrowth.Domain.Entities.Abstractions.Types;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Domain.Entities.AppData.Objects;

namespace WildGrowth.BusinessEvents.Payloads;

/// <summary>
///     Payload for <see cref="Character"/> details.
/// </summary>
public class CharacterDetailsPayload
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }
    public required string ClassType { get; init; }
    public required string ILvl { get; init; }
    public required IEnumerable<TrackerItemResponse> Tracker { get; init; } = [];

    /// <summary>
    ///     Response for the <see cref="TrackerItem"/> entity.
    /// </summary>
    public class TrackerItemResponse
    {
        public required string RaidType { get; init; }
        public RaidProgress Progress { get; init; }
        public string? Mode { get; init; }
        public int? Gate { get; init; }
    }
}
