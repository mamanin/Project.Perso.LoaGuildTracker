using WildGrowth.Domain.Entities.Configurations;

namespace WildGrowth.Domain.Entities.AppData.Objects;

/// <summary>
///     <see cref="Raid"/> preferences entity.
/// </summary>
public class RaidPreference
{
    /// <summary>
    ///     Type of the raid.
    /// </summary>
    public required string RaidType { get; init; }

    /// <summary>
    ///     If the raid is hidden in the user interface.
    /// </summary>
    public bool IsHidden { get; init; }
}
