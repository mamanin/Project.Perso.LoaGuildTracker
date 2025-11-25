using WildGrowth.Domain.Entities.Abstractions.Types;

namespace WildGrowth.Domain.Entities.AppData.Objects;

/// <summary>
///     Tracker item entity.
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

    /// <summary>
    ///     Creates a new instance of <see cref="TrackerItem"/>.
    /// </summary>
    /// <param name="raidType"></param>
    /// <param name="progress"></param>
    /// <param name="mode"></param>
    /// <param name="gate"></param>
    /// <returns></returns>
    public static TrackerItem Create(string raidType, RaidProgress progress, string? mode = null, int? gate = null)
        => new()
        {
            RaidType = raidType,
            Progress = progress,
            Mode = mode,
            Gate = gate
        };
}
