using WildGrowth.Domain.Entities.Tables;

namespace WildGrowth.Repositories.Tables;

/// <summary>
///     Represents a repository for a <see cref="GuildCharacterRelation"/>.
/// </summary>
public interface IGuildCharacterRelationRepository
{
    /// <summary>
    ///     Get a <see cref="GuildCharacterRelation"/> by its primary key.
    /// </summary>
    /// <param name="guildId"></param>
    /// <param name="characterId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<GuildCharacterRelation?> GetAsync(Guid guildId, Guid characterId, CancellationToken cancellationToken = default);
    
    /// <summary>
    ///     Get all <see cref="GuildCharacterRelation"/> for a given guild.
    /// </summary>
    /// <param name="guildId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<GuildCharacterRelation[]> GetByGuildIdAsync(Guid guildId, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Get all <see cref="GuildCharacterRelation"/> for a given character.
    /// </summary>
    /// <param name="characterId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<GuildCharacterRelation[]> GetByCharacterIdAsync(Guid characterId, CancellationToken cancellationToken = default);
    
    /// <summary>
    ///     Get all <see cref="GuildCharacterRelation"/> for a given user in a guild.
    /// </summary>
    /// <param name="guildId"></param>
    /// <param name="userId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<Dictionary<Guid, string>> GetDictionaryByUserIdAsync(Guid guildId, Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Create a new <see cref="GuildCharacterRelation"/>.
    /// </summary>
    /// <param name="guildCharacter"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task CreateAsync(GuildCharacterRelation guildCharacter, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Remove a <see cref="GuildCharacterRelation"/>.
    /// </summary>
    /// <param name="userCharacter"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task RemoveAsync(GuildCharacterRelation userCharacter, CancellationToken cancellationToken = default);
}
