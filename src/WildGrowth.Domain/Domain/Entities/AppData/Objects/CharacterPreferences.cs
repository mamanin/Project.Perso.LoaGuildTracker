namespace WildGrowth.Domain.Domain.Entities.AppData.Objects;

/// <summary>
///     Represents the character preferences entity.
/// </summary>
public record CharacterPreferences
{
    /// <summary>
    ///     Identifier of the character.
    /// </summary>
    public Guid CharacterId { get; init; }

    /// <summary>
    ///     List of tracker preferences.
    /// </summary>
    public required ICollection<TrackerItem> TrackerPreferences { get; init; } = default!;
}
