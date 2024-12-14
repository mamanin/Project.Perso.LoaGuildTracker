using WildGrowth.Domain.Entities.Abstractions.Types;

namespace WildGrowth.Domain.Entities.AppData.Objects;

public record Tracker
{
    public required string RaidType { get; init; }
    public RaidProgress Progress { get; init; }
    public GateDifficultyType Difficulty { get; init; }
    public int GateNumber { get; init; }
}
