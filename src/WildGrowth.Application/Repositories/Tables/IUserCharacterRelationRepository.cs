using WildGrowth.Domain.Entities.Tables;

namespace WildGrowth.Repositories.Tables;

/// <summary>
///     Repository for a <see cref="UserCharacterRelation"/>.
/// </summary>
public interface IUserCharacterRelationRepository
{
    /// <summary>
    ///     Retrieve a <see cref="UserCharacterRelation"/>.
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="characterId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<UserCharacterRelation?> GetAsync(Guid userId, Guid characterId, CancellationToken cancellationToken = default);

    /// <summary>
    ///     List all <see cref="UserCharacterRelation"/> for a given user.
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<UserCharacterRelation[]> ListByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Creates a new <see cref="UserCharacterRelation"/>.
    /// </summary>
    /// <param name="userCharacter"></param>
    /// <returns></returns>
    void Create(UserCharacterRelation userCharacter);
}
