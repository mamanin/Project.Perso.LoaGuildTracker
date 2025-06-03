using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Domain.Entities.AppData.Objects;

namespace WildGrowth.Application.Models.Responses;

/// <summary>
///     Response for the <see cref="UserPreferences" /> entity including the
///     <see cref="UserPreferences.RaidsPreferences" />.
/// </summary>
public class UserRaidsPreferencesResponse
{
    public required Guid Id { get; init; }
    public required IEnumerable<RaidPreferences> RaidsPreferences { get; init; }
}
