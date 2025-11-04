using WildGrowth.Domain.Entities.Tables;

namespace WildGrowth.Repositories.Tables;

/// <summary>
///     Repository for the <see cref="GuildEventRelation"/> entity.
/// </summary>
public interface IGuildEventRelationRepository
{
    /// <summary>
    ///     List all <see cref="GuildEventRelation"/> for a given guild.
    /// </summary>
    /// <param name="guildId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<GuildEventRelation[]> ListByGuildIdAsync(Guid guildId, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Create a new <see cref="GuildEventRelation"/>.
    /// </summary>
    /// <param name="guildEvent"></param>
    void Create(GuildEventRelation guildEvent);
}
