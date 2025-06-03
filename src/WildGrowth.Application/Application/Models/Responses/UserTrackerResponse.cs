using System.Text.Json.Serialization;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Domain.Entities.Tables;

namespace WildGrowth.Application.Models.Responses;

/// <summary>
///     Response for the <see cref="Character.Tracker" /> for a <see cref="User" />.
/// </summary>
public class UserTrackerResponse
{
    public required Guid UserId { get; init; }
    public required string Pseudo { get; init; }
    public required int Order { get; init; }
    public IEnumerable<CharacterDetailsResponse> Characters { get; set; } = [];

    [JsonIgnore]
    public IEnumerable<Guid> CharactersIds { get; set; } = [];
}

/// <summary>
///     Extension for the <see cref="UserTrackerResponse" />.
/// </summary>
public static class UserTrackerResponseExtension
{
    /// <summary>
    ///     Register the characters for the <see cref="UserTrackerResponse" />.
    /// </summary>
    /// <param name="user"></param>
    /// <param name="characters"></param>
    /// <param name="charactersDetails"></param>
    /// <returns></returns>
    public static UserTrackerResponse RegisterCharacters(this UserTrackerResponse user, GuildCharacterRelation[] characters, CharacterDetailsResponse[] charactersDetails)
    {
        user.CharactersIds = characters
            .Where(x => x.UserId == user.UserId)
            .Select(x => x.CharacterId);

        user.Characters = charactersDetails
            .Where(x => user.CharactersIds.Any(y => y == x.Id))
            .OrderByDescending(x => x.ILvl);

        return user;
    }
}
