using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Domain.Entities.Tables;

namespace WildGrowth.Repositories.Tables;

/// <summary>
///     Repository for a <see cref="UserGuildRelation"/>.
/// </summary>
public interface IUserGuildRelationRepository
{
    /// <summary>
    ///     Check if a <see cref="UserGuildRelation"/> exists by its composite key.
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="guildId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<bool> ExistsAsync(Guid userId, Guid guildId, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Get a <see cref="UserGuildRelation"/> by its composite key.
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="guildId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<UserGuildRelation?> FindAsync(Guid userId, Guid guildId, CancellationToken cancellationToken = default);

    /// <summary>
    ///     List all <see cref="GuildCharacterRelation"/> for a given guild.
    /// </summary>
    /// <param name="guildId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<UserGuildRelation[]> ListByGuildAsync(Guid guildId, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Get the list of <see cref="Guild"/> related to a <see cref="User"/>.
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<Dictionary<Guid, string>> ListByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Creates a new <see cref="UserGuildRelation"/>.
    /// </summary>
    /// <param name="userGuild"></param>
    /// <returns></returns>
    void Create(UserGuildRelation userGuild);
}
