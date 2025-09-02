using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Domain.Entities.AppData.Objects;

namespace WildGrowth.Application.Models.Responses;

/// <summary>
///     Response for the <see cref="User"/> entity.
/// </summary>
public class UserResponse
{
    public required Guid Id { get; init; }
    public required string Pseudo { get; init; }
    public required UserPreferencesResponse Preferences { get; init; }

    /// <summary>
    ///     Response for the <see cref="UserPreferences"/> entity.
    /// </summary>
    public class UserPreferencesResponse
    {
        public required ICollection<RaidPreferenceResponse> RaidPreferences { get; init; }
    }

    /// <summary>
    ///     Response for the <see cref="RaidPreference"/> entity.
    /// </summary>
    public class RaidPreferenceResponse
    {
        public required string RaidType { get; init; }
        public bool IsHidden { get; init; }
    }
}
