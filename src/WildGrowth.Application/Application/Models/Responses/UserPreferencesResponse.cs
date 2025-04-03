using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Domain.Entities.AppData.Objects;

namespace WildGrowth.Application.Models.Responses;

/// <summary>
///     Response for the <see cref="UserPreferences"/> entity.
/// </summary>
public class UserPreferencesResponse
{
    public required Guid Id { get; init; }
    public required IEnumerable<RaidPreferences> RaidsPreferences { get; init; }
    public required IEnumerable<CharacterPreferences> CharactersPreferences { get; init; }
}
