using Riok.Mapperly.Abstractions;
using WildGrowth.Application.Application.Models.Responses;
using WildGrowth.Domain.Domain.Entities.Tables;

namespace WildGrowth.Application.Application.Mappers.Tables;

/// <summary>
///     Mapper for the <see cref="UserGuildRelation"/> entity.
/// </summary>
[Projectable, Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class UserGuildRelationMapper
{
    /// <summary>
    ///     Map a <see cref="UserGuildRelation"/> to a <see cref="UserTrackerResponse"/>.
    /// </summary>
    /// <param name="characterCreatedEvent"></param>
    /// <returns></returns>
    [MapperIgnoreTarget(nameof(UserTrackerResponse.Characters))]
    [MapperIgnoreTarget(nameof(UserTrackerResponse.CharactersIds))]
    public static partial UserTrackerResponse MapToUserTrackerResponse(UserGuildRelation characterCreatedEvent);
}
