using Riok.Mapperly.Abstractions;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Domain.Entities.AppData;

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
}
