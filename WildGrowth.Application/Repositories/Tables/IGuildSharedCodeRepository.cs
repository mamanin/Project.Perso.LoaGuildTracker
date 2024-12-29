using WildGrowth.Domain.Entities.Tables;

namespace WildGrowth.Application.Repositories.Tables;

/// <summary>
///     Represents a repository for a <see cref="GuildSharedCode"/>.
/// </summary>
public interface IGuildSharedCodeRepository
{
    /// <summary>
    ///     Creates a new <see cref="GuildSharedCode"/>.
    /// </summary>
    /// <param name="guildSharedCode"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task CreateAsync(GuildSharedCode guildSharedCode, CancellationToken cancellationToken);
}
