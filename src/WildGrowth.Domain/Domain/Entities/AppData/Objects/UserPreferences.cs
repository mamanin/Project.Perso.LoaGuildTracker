namespace WildGrowth.Domain.Entities.AppData.Objects;

/// <summary>
///     <see cref="User"/> preferences entity.
/// </summary>
public class UserPreferences
{
    /// <summary>
    ///     Raid preferences for the user.
    /// </summary>
    public required ICollection<RaidPreference> RaidPreferences { get; init; } = [];

    /// <summary>
    ///     Update the user's raid preferences.
    /// </summary>
    /// <param name="preference"></param>
    /// <exception cref="NotImplementedException"></exception>
    public void UpdateRaidPreference(RaidPreference preference)
    {
        var existingItem = RaidPreferences
            .FirstOrDefault(x => x.RaidType == preference.RaidType);

        if (existingItem is not null)
            RaidPreferences.Remove(existingItem);

        if (preference.IsHidden)
            RaidPreferences.Add(preference);
    }
}
