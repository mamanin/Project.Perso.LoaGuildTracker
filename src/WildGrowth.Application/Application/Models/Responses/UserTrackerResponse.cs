using System.Text.Json.Serialization;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Domain.Entities.Tables;

namespace WildGrowth.Application.Models.Responses;

/// <summary>
///     Response for the <see cref="Character.Tracker"/> for a <see cref="User"/>.
/// </summary>
public class UserTrackerResponse
{
    public required Guid UserId { get; init; }
    public string? Pseudo { get; init; }
    public int? Order { get; init; }
    public IEnumerable<CharacterTrackerResponse> Characters { get; set; } = [];

    [JsonIgnore]
    public IEnumerable<Guid> CharactersIds { get; set; } = [];

    /// <summary>
    ///     Creates a new <see cref="UserTrackerResponse"/>.
    /// </summary>
    /// <param name="userId"></param>
    /// <returns></returns>
    public static UserTrackerResponse Create(Guid userId)
        => new()
        {
            UserId = userId
        };
}

/// <summary>
///     Extension for the <see cref="UserTrackerResponse"/>.
/// </summary>
public static class UserTrackerResponseExtension
{
    /// <summary>
    ///     Register the characters for the <see cref="UserTrackerResponse"/> from the given <see cref="UserCharacterRelation"/>s and <see cref="CharacterTrackerResponse"/>s.
    /// </summary>
    /// <param name="response"></param>
    /// <param name="characters"></param>
    /// <param name="charactersDetails"></param>
    /// <returns></returns>
    public static UserTrackerResponse RegisterCharacters(
        this UserTrackerResponse response,
        IEnumerable<UserCharacterRelation> characters,
        IEnumerable<CharacterTrackerResponse> charactersDetails)
    {
        response.CharactersIds = characters
            .Select(x => x.CharacterId);

        return response.RegisterCharactersDetails(charactersDetails);
    }

    /// <summary>
    ///     Register the characters for the <see cref="UserTrackerResponse"/> from the given <see cref="GuildCharacterRelation"/>s and <see cref="CharacterTrackerResponse"/>s.
    /// </summary>
    /// <param name="response"></param>
    /// <param name="characters"></param>
    /// <param name="charactersDetails"></param>
    /// <returns></returns>
    public static UserTrackerResponse RegisterCharacters(
        this UserTrackerResponse response,
        IEnumerable<GuildCharacterRelation> characters,
        IEnumerable<CharacterTrackerResponse> charactersDetails)
    {
        response.CharactersIds = characters
            .Where(x => x.UserId == response.UserId)
            .Select(x => x.CharacterId);

        return response.RegisterCharactersDetails(charactersDetails);
    }

    /// <summary>
    ///     Register the characters details for the <see cref="UserTrackerResponse"/> from the given <see cref="CharacterTrackerResponse"/>s.
    /// </summary>
    /// <param name="response"></param>
    /// <param name="charactersDetails"></param>
    /// <returns></returns>
    private static UserTrackerResponse RegisterCharactersDetails(this UserTrackerResponse response, IEnumerable<CharacterTrackerResponse> charactersDetails)
    {
        response.Characters = charactersDetails
            .Where(x => response.CharactersIds.Any(y => y == x.Id));

        return response;
    }
}
