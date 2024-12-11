using WildGrowth.Domain.Entities.Abstractions;
using WildGrowth.Domain.Entities.Configurations.Objects;
using WildGrowth.Domain.Entities.Configurations.Types;

namespace WildGrowth.Application.Responses;

public class RaidResponse
{
    public required string Id { get; set; }
    public required string Label { get; set; }
    public required string Type { get; set; }
    public required string ImageUrl { get; init; }
    public required int Order { get; init; }
    public required IDictionary<GateType, IEnumerable<Gate>> Gates { get; set; }
}