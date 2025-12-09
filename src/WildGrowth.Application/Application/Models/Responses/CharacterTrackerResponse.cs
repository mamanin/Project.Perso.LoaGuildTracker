using WildGrowth.Domain.Entities.Abstractions.Types;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Domain.Entities.AppData.Objects;

namespace WildGrowth.Application.Models.Responses;

/// <summary>
///     Response for the <see cref="Character"/> entity with tracker.
/// </summary>
public class CharacterTrackerResponse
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

/// <summary>
///     Response for the <see cref="Character"/> entity with reset tracker.
/// </summary>
#pragma warning disable S2094 // Classes should not be empty
public class CharacterResetTrackerResponse : CharacterTrackerResponse;
#pragma warning restore S2094
