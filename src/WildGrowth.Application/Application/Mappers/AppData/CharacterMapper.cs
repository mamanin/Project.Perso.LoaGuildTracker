using Riok.Mapperly.Abstractions;
using WildGrowth.Application.Models.Requests;
using WildGrowth.Application.Models.Responses;
using WildGrowth.BusinessEvents.Payloads;
using WildGrowth.Core.Mapper.Attributes;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Domain.Entities.AppData.Objects;

namespace WildGrowth.Application.Mappers.AppData;

/// <summary>
///     Mapper for the <see cref="Character"/> entity.
/// </summary>
[Projectable, Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class CharacterMapper
{
    /// <summary>
    ///     Map a <see cref="Character"/> to a <see cref="CharacterResponse"/>.
    /// </summary>
    /// <param name="character"></param>
    /// <returns></returns>
    [MapProperty(nameof(Character.CharacterId), nameof(CharacterResponse.Id))]
    public static partial CharacterResponse MapToCharacterResponse(Character character);

    /// <summary>
    ///     Map a <see cref="Character"/> to a <see cref="CharacterTrackerResponse"/>.
    /// </summary>
    /// <param name="character"></param>
    /// <returns></returns>
    [MapProperty(nameof(Character.CharacterId), nameof(CharacterTrackerResponse.Id))]
    public static partial CharacterTrackerResponse MapToCharacterTrackerResponse(Character character);

    /// <summary>
    ///     Map a <see cref="Character"/> to a <see cref="CharacterResetTrackerResponse"/>.
    /// </summary>
    /// <param name="character"></param>
    /// <returns></returns>
    [MapProperty(nameof(Character.CharacterId), nameof(CharacterResetTrackerResponse.Id))]
    [MapProperty(nameof(Character.Preferences.ResetTracker), nameof(CharacterResetTrackerResponse.Tracker))]
    public static partial CharacterResetTrackerResponse MapToCharacterResetTrackerResponse(Character character);

    /// <summary>
    ///     Map a <see cref="Character"/> to a <see cref="CharacterDetailsPayload"/>.
    /// </summary>
    /// <param name="character"></param>
    /// <returns></returns>
    [MapProperty(nameof(Character.CharacterId), nameof(CharacterResponse.Id))]
    public static partial CharacterDetailsPayload MapToCharacterDetailsPayload(Character character);

    /// <summary>
    ///     Map a <see cref="UpdateCharacterTrackerRequest"/> to a <see cref="TrackerItem"/>.
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    public static partial TrackerItem MapToTrackerItem(UpdateCharacterTrackerRequest request);
}
