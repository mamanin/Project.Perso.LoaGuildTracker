using System.Text.Json.Serialization;
using WildGrowth.Application.Mappers;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Domain.Entities.Tables;

namespace WildGrowth.Application.Models.Responses;

/// <summary>
///     Response for the <see cref="Character.Tracker"/> for a <see cref="User"/>.
/// </summary>
public class UserTrackerResponse
{
    public required Guid UserId { get; init; }
    public required string Pseudo { get; init; }
    public required int Order { get; init; }
    public IEnumerable<CharacterDetailsResponse> Characters { get; set; } = [];

    [JsonIgnore]
    public IEnumerable<Guid> CharactersIds { get; set; } = [];

    public static UserTrackerResponse Create(UserTrackerResponse user, GuildCharacterRelation[] characters, CharacterDetailsResponse[] charactersDetailsB)
    {
        user.CharactersIds = characters
            .Where(x => x.UserId == user.UserId)
            .Select(x => x.CharacterId);

        user.Characters = charactersDetailsB
            .Where(x => user.CharactersIds.Any(y => y == x.Id))
            .OrderByDescending(x => x.ILvl);

        return user;
    }
}
