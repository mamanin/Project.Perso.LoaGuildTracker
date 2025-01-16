using WildGrowth.Application.Models.Responses;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Domain.Entities.Tables;

namespace WildGrowth.Application.Repositories.Tables;

/// <summary>
///     Represents a repository for a <see cref="GuildSharedCode"/>.
/// </summary>
public interface IGuildSharedCodeRepository
{
    /// <summary>
    ///     Gets a <see cref="GuildSharedCode"/> by its <see cref="GuildSharedCode.SharedCode"/>.
    /// </summary>
    /// <param name="sharedCode"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<GuildSharedCode?> GetByCodeAsync(Guid sharedCode, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Gets a <see cref="GuildSharedCode"/> by its <see cref="Guild.GuildId"/>.
    /// </summary>
    /// <param name="guildId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<GuildSharedCode?> GetCodeAsync(Guid guildId, CancellationToken cancellationToken);

    /// <summary>
    ///     Creates a new <see cref="GuildSharedCode"/>.
    /// </summary>
    /// <param name="guildSharedCode"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task CreateAsync(GuildSharedCode guildSharedCode, CancellationToken cancellationToken);
}
