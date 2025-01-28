using WildGrowth.Domain.Domain.Entities.Configurations;
using WildGrowth.Domain.Domain.Entities.Configurations.Objects;

namespace WildGrowth.Application.Application.Models.Responses;

/// <summary>
///     Response for the <see cref="Raid"/> entity.
/// </summary>
public class RaidResponse
{
    public required string Label { get; init; }
    public required string Type { get; init; }
    public required string ImageUrl { get; init; }
    public required int Order { get; init; }
    public required IReadOnlyDictionary<string, List<Gate>> Gates { get; set; }
}
