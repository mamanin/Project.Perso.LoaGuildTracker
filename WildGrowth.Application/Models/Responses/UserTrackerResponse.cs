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
}

/// <summary>
///     Extensions for the <see cref="UserTrackerResponse"/>.
/// </summary>
public static class UserTrackerResponseExtensions
{
    /// <summary>
    ///     Create a response for the <see cref="UserTrackerResponse"/>.
    /// </summary>
    /// <param name="users"></param>
    /// <param name="characters"></param>
    /// <returns></returns>
    public static List<UserTrackerResponse> CreateResponse(UserGuildRelation[] users, GuildCharacterRelation[] characters)
    {
        var result = users
            .Select(user => user.MapTo<UserTrackerResponse>())
            .OrderBy(user => user.Order)
            .ToList();

        foreach (var user in result)
        {
            user.CharactersIds = characters
                .Where(x => x.UserId == user.UserId)
                .Select(x => x.CharacterId);
        }

        return result;
    }

    /// <summary>
    ///     Populate the response for the <see cref="UserTrackerResponse"/>.
    /// </summary>
    /// <param name="trackers"></param>
    /// <param name="characters"></param>
    /// <returns></returns>
    public static List<UserTrackerResponse> PopulateTrackerResponse(this List<UserTrackerResponse> trackers, List<CharacterDetailsResponse> characters)
    {
        foreach (var tracker in trackers)
        {
            tracker.Characters = characters
                .Where(x => tracker.CharactersIds
                    .Any(y => y == x.CharacterId))
                .OrderByDescending(x => x.ILvl);
        }

        return trackers;
    }
}
