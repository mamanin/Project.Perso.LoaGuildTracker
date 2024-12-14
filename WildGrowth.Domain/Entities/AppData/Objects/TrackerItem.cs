using WildGrowth.Domain.Entities.Abstractions.Types;

namespace WildGrowth.Domain.Entities.AppData.Objects;

/// <summary>
///     Class for a tracker item
/// </summary>
public record TrackerItem
{
    /// <summary>
    ///     Type of the raid.
    /// </summary>
    public required string RaidType { get; init; }

    /// <summary>
    ///     Progress of the gate.
    /// </summary>
    public RaidProgress Progress { get; init; }

    /// <summary>
    ///     Difficulty of the gate.
    /// </summary>
    public GateDifficultyType Difficulty { get; init; }

    /// <summary>
    ///     Number of the gate.
    /// </summary>
    public int GateNumber { get; init; }
}
