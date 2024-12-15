using Riok.Mapperly.Abstractions;
using WildGrowth.Application.Application.Commands;
using WildGrowth.Application.Models.Requests;
using WildGrowth.Application.Models.Responses;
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
    ///     Map a <see cref="CreateCharacterCommand"/> to a <see cref="Character"/>.
    /// </summary>
    /// <param name="request"></param>
    /// <param name="userId"></param>
    /// <returns></returns>
    public static Character MapToCharacter(CreateCharacterRequest request, Guid userId)
        => Character.Create(userId, request.Name, request.ClassType, request.ILvl);

    /// <summary>
    ///     Map a <see cref="Character"/> to a <see cref="CharacterResponse"/>.
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    public static partial CharacterResponse MapFromCharacter(Character request);
}
