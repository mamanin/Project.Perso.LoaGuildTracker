using WildGrowth.Domain.Domain.Entities.Tables;

namespace WildGrowth.Application.Repositories.Tables;

/// <summary>
///     Represents a repository for a <see cref="UserCharacterRelation"/>.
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
    public Task<UserCharacterRelation?> GetAsync(
        Guid userId,
        Guid characterId,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Get all <see cref="UserCharacterRelation"/> for a given user.
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<UserCharacterRelation[]> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken);

    /// <summary>
    ///     Creates a new <see cref="UserCharacterRelation"/>.
    /// </summary>
    /// <param name="userCharacter"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task CreateAsync(UserCharacterRelation userCharacter, CancellationToken cancellationToken);
}
