using WildGrowth.Domain.Domain.Entities.Abstractions.Types;

namespace WildGrowth.Domain.Domain.Entities.AppData.Objects;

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
    ///     Mode of the gate.
    /// </summary>
    public string? Mode { get; init; }

    /// <summary>
    ///     Number of the gate.
    /// </summary>
    public int? Gate { get; init; }
}
