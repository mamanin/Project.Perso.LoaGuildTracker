using WildGrowth.Domain.Entities.Abstractions.Types;

namespace WildGrowth.Domain.Entities.AppData.Objects;

/// <summary>
///     <see cref="Character"/> preferences entity.
/// </summary>
public class CharacterPreferences
{
    /// <summary>
    ///     The reset tracker items for the character.
    /// </summary>
    public required ICollection<TrackerItem> ResetTracker { get; init; } = [];

    /// <summary>
    ///     Copies the reset tracker items.
    /// </summary>
    /// <returns></returns>
    public ICollection<TrackerItem> CopyResetTracker()
        => ResetTracker
            .Select(x => x with { })
            .ToList();

    /// <summary>
    ///     Updates the reset tracker preferences for the <see cref="Character"/>.
    /// </summary>
    /// <param name="item"></param>
    public void UpdateResetTracker(TrackerItem item)
    {
        var existingItem = ResetTracker
            .FirstOrDefault(x => x.RaidType == item.RaidType);

        if (existingItem is not null)
            ResetTracker.Remove(existingItem);

        if (item.Progress is not RaidProgress.No)
            ResetTracker.Add(item);
    }
}
