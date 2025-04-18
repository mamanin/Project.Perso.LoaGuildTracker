namespace WildGrowth.Domain.Entities.AppData.Objects;

/// <summary>
///     Represents the raid preferences entity.
/// </summary>
public record RaidPreferences
{
    /// <summary>
    ///     Label of the raid.
    /// </summary>
    public Guid Label { get; init; }

    /// <summary>
    ///     Determines if the raid is displayed.
    /// </summary>
    public bool IsDisplayed { get; init; }
}
