using Riok.Mapperly.Abstractions;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Core.Mapper.Attributes;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Domain.Entities.Tables;

namespace WildGrowth.Application.Mappers.Tables;

/// <summary>
///     Mapper for the <see cref="GuildSharedCode"/> entity.
/// </summary>
[Projectable, Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class GuildSharedCodeMapper
{
    /// <summary>
    ///     Map a <see cref="GuildSharedCode"/> to a <see cref="GuildResponse"/>.
    /// </summary>
    /// <param name="guildSharedCode"></param>
    /// <returns></returns>
    [MapProperty(nameof(GuildSharedCode.GuildId), nameof(GuildResponse.Id))]
    [MapProperty(nameof(GuildSharedCode.GuildName), nameof(GuildResponse.Name))]
    [MapperIgnoreTarget(nameof(GuildResponse.Owner))]
    public static partial GuildResponse MapToGuildResponse(GuildSharedCode guildSharedCode);

    /// <summary>
    ///     Map a <see cref="GuildSharedCode"/> to a <see cref="GuildSharedCodeResponse"/>.
    /// </summary>
    /// <param name="guildSharedCode"></param>
    /// <returns></returns>
    public static partial GuildSharedCodeResponse MapToGuildSharedCodeResponse(GuildSharedCode guildSharedCode);
}
