using Riok.Mapperly.Abstractions;
using WildGrowth.Domain.Entities.Relations;
using WildGrowth.Domain.Events;

namespace WildGrowth.Application.Mappers.Relations;

/// <summary>
///     Mapper for the <see cref="UserCharacterRelation"/> entity.
/// </summary>
[Projectable, Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class UserCharacterRelationMapper
{
    /// <summary>
    ///     Map a <see cref="CharacterCreatedEvent"/> to a <see cref="UserCharacterRelation"/>.
    /// </summary>
    /// <param name="characterCreatedEvent"></param>
    /// <returns></returns>
    [MapperIgnoreTarget(nameof(UserCharacterRelation.ETag))]
    [MapperIgnoreTarget(nameof(UserCharacterRelation.RowKey))]
    [MapperIgnoreTarget(nameof(UserCharacterRelation.Timestamp))]
    [MapperIgnoreTarget(nameof(UserCharacterRelation.PartitionKey))]
    public static partial UserCharacterRelation MapToUserCharacterRelation(CharacterCreatedEvent characterCreatedEvent);
}
