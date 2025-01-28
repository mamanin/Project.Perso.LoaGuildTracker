using WildGrowth.Domain.Domain.Entities.AppData;
using WildGrowth.Domain.Domain.Entities.AppData.Objects;

namespace WildGrowth.Application.Application.Models.Responses;

/// <summary>
///     Response for the <see cref="Character"/> entity with tracker.
/// </summary>
public class CharacterDetailsResponse
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }
    public required string ClassType { get; init; }
    public required string ILvl { get; init; }
    public required IEnumerable<TrackerItem> Tracker { get; init; } = [];
}
