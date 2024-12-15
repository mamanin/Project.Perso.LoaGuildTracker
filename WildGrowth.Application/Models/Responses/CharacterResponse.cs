using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Domain.Entities.AppData.Objects;

namespace WildGrowth.Application.Models.Responses;

/// <summary>
///     Response for the <see cref="Character"/> entity.
/// </summary>
public class CharacterResponse
{
    public required string Id { get; init; }
    public required string CharacterId { get; init; }
    public required string Name { get; init; }
    public required string ClassType { get; init; }
    public required string ILvl { get; init; }
    public required List<TrackerItem> Tracker { get; init; } = default!;
}
