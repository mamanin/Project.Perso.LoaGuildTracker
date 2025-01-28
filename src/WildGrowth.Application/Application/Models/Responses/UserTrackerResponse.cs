using System.Text.Json.Serialization;
using WildGrowth.Application.Application.Mappers;
using WildGrowth.Domain.Domain.Entities.AppData;
using WildGrowth.Domain.Domain.Entities.Tables;

namespace WildGrowth.Application.Application.Models.Responses;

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

    public static UserTrackerResponse Create(UserGuildRelation user, GuildCharacterRelation[] characters, CharacterDetailsResponse[] charactersDetailsB)
    {
        var result = user.MapTo<UserTrackerResponse>();

        result.CharactersIds = characters
            .Where(x => x.UserId == user.UserId)
            .Select(x => x.CharacterId);

        result.Characters = charactersDetailsB
            .Where(x => result.CharactersIds.Any(y => y == x.Id))
            .OrderByDescending(x => x.ILvl);

        return result;
    }
}
