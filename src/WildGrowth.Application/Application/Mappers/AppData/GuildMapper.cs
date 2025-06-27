using Riok.Mapperly.Abstractions;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Core.Mapper.Attributes;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Domain.Entities.Tables;

namespace WildGrowth.Application.Mappers.AppData;

/// <summary>
///     Mapper for the <see cref="Guild"/> entity.
/// </summary>
[Projectable, Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class GuildMapper
{
    /// <summary>
    ///     Map a <see cref="Guild"/> to a <see cref="GuildResponse"/>.
    /// </summary>
    /// <param name="guild"></param>
    /// <returns></returns>
    [MapProperty(nameof(Guild.GuildId), nameof(GuildResponse.Id))]
    public static partial GuildResponse MapToGuildResponse(Guild guild);
}
