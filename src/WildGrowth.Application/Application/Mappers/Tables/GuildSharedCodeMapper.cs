using Riok.Mapperly.Abstractions;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Core.Mapper.Attributes;
using WildGrowth.Domain.Entities.Tables;

namespace WildGrowth.Application.Mappers.Tables;

/// <summary>
///     Mapper for the <see cref="GuildSharedCode"/> entity.
/// </summary>
[Projectable, Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class GuildSharedCodeMapper
{
    /// <summary>
    ///     Map a <see cref="GuildSharedCode"/> to a <see cref="GuildSharedCodeResponse"/>.
    /// </summary>
    /// <param name="characterCreatedEvent"></param>
    /// <returns></returns>
    public static partial GuildSharedCodeResponse MapToGuildSharedCodeResponse(GuildSharedCode characterCreatedEvent);
}
