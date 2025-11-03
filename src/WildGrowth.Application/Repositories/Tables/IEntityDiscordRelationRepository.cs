using WildGrowth.Domain.Entities.Tables;

namespace WildGrowth.Repositories.Tables;

/// <summary>
///     Repository for a <see cref="EntityDiscordRelation"/>.
/// </summary>
public interface IEntityDiscordRelationRepository
{
    /// <summary>
    ///     Retrieves a <see cref="EntityDiscordRelation"/> by its primary key.
    /// </summary>
    /// <param name="entityType"></param>
    /// <param name="discordKey"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<EntityDiscordRelation?> GetAsync(string entityType, string discordKey, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Creates a new <see cref="EntityDiscordRelation"/>.
    /// </summary>
    /// <param name="entityDiscord"></param>
    void Create(EntityDiscordRelation entityDiscord);

    /// <summary>
    ///     Removes a <see cref="EntityDiscordRelation"/>.
    /// </summary>
    /// <param name="entityDiscord"></param>
    void Remove(EntityDiscordRelation entityDiscord);
}
