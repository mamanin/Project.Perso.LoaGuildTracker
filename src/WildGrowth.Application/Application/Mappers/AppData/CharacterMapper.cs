using Riok.Mapperly.Abstractions;
using WildGrowth.Application.Models.Requests;
using WildGrowth.Application.Models.Responses;
using WildGrowth.BusinessEvents.Objects;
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
    /// <param name="request"></param>
    /// <returns></returns>
    [MapProperty(nameof(Character.CharacterId), nameof(CharacterResponse.Id))]
    public static partial CharacterResponse MapToCharacterResponse(Character request);

    /// <summary>
    ///     Map a <see cref="Character"/> to a <see cref="CharacterDetailsResponse"/>.
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [MapProperty(nameof(Character.CharacterId), nameof(CharacterResponse.Id))]
    public static partial CharacterDetailsResponse MapToCharacterDetailsResponse(Character request);

    /// <summary>
    ///     Map a <see cref="Character"/> to a <see cref="CharacterDetailsPayload"/>.
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [MapProperty(nameof(Character.CharacterId), nameof(CharacterResponse.Id))]
    public static partial CharacterDetailsPayload MapToCharacterDetailsPayload(Character request);

    /// <summary>
    ///     Map a <see cref="UpdateCharacterTrackerRequest"/> to a <see cref="TrackerItem"/>.
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    public static partial TrackerItem MapToTrackerItem(UpdateCharacterTrackerRequest request);
}
