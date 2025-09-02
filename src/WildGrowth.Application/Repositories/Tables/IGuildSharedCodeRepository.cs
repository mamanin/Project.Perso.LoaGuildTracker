using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Domain.Entities.Tables;

namespace WildGrowth.Repositories.Tables;

/// <summary>
///     Repository for a <see cref="GuildSharedCode"/>.
/// </summary>
public interface IGuildSharedCodeRepository
{
    /// <summary>
    ///     Gets a <see cref="GuildSharedCode"/> by its <see cref="Guild.GuildId"/>.
    /// </summary>
    /// <param name="guildId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<GuildSharedCode?> GetAsync(Guid guildId, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Gets a <see cref="GuildSharedCode"/> by its <see cref="GuildSharedCode.SharedCode"/>.
    /// </summary>
    /// <param name="sharedCode"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<GuildSharedCode?> GetByCodeAsync(Guid sharedCode, CancellationToken cancellationToken = default);

    /// <summary>
    ///     List all <see cref="GuildSharedCode"/> for a given guild.
    /// </summary>
    /// <param name="guildId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<GuildSharedCode[]> ListAsync(Guid guildId, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Creates a new <see cref="GuildSharedCode"/>.
    /// </summary>
    /// <param name="guildSharedCode"></param>
    /// <returns></returns>
    void Create(GuildSharedCode guildSharedCode);

    /// <summary>
    ///     Remove multiple <see cref="GuildSharedCode"/>.
    /// </summary>
    /// <param name="guildSharedCodes"></param>
    void RemoveMany(IEnumerable<GuildSharedCode> guildSharedCodes);
}
