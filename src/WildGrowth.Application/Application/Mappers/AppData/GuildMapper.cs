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
    /// <param name="request"></param>
    /// <returns></returns>
    [MapProperty(nameof(Guild.GuildId), nameof(GuildResponse.Id))]
    public static partial GuildResponse MapToGuildResponse(Guild request);

    /// <summary>
    ///     Map a <see cref="Guild"/> to a <see cref="GuildSharedCode"/>.
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [MapProperty(nameof(GuildSharedCode.GuildId), nameof(GuildResponse.Id))]
    [MapProperty(nameof(GuildSharedCode.GuildName), nameof(GuildResponse.Name))]
    [MapperIgnoreTarget(nameof(GuildResponse.Owner))]
    public static partial GuildResponse MapToGuildResponse(GuildSharedCode request);
}
