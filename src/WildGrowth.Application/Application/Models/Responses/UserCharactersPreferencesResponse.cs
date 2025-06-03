using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Domain.Entities.AppData.Objects;

namespace WildGrowth.Application.Models.Responses;

/// <summary>
///     Response for the <see cref="UserPreferences" /> entity including the
///     <see cref="UserPreferences.CharactersPreferences" />.
/// </summary>
public class UserCharactersPreferencesResponse
{
    public required Guid Id { get; init; }
    public required IEnumerable<CharacterPreferences> CharactersPreferences { get; init; }
}
