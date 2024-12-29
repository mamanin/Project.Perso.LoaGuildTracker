using WildGrowth.Application.Repositories.Tables.Abstractions;
using WildGrowth.Domain.Entities.Tables;

namespace WildGrowth.Application.Repositories.Tables;

/// <summary>
///     Represents a repository for a <see cref="GuildCharacterRelation"/>.
/// </summary>
public interface IGuildCharacterRelationRepository : IRelationRepository
{
    /// <summary>
    ///     Create a new <see cref="GuildCharacterRelation"/>.
    /// </summary>
    /// <param name="guildCharacter"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task CreateAsync(GuildCharacterRelation guildCharacter, CancellationToken cancellationToken);
}
