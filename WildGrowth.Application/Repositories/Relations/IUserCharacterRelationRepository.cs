using WildGrowth.Application.Repositories.Relations.Abstractions;
using WildGrowth.Domain.Entities.Relations;

namespace WildGrowth.Application.Repositories.Relations;

/// <summary>
///     Represents a repository for a <see cref="UserCharacterRelation"/>.
/// </summary>
public interface IUserCharacterRelationRepository : IAgentRelationRepository
{
    /// <summary>
    ///     Creates a new <see cref="UserCharacterRelation"/>.
    /// </summary>
    /// <param name="userCharacter"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task CreateAsync(UserCharacterRelation userCharacter, CancellationToken cancellationToken);
}
