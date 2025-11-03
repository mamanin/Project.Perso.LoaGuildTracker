using WildGrowth.Core.TableSet.Abstractions;
using WildGrowth.Core.TableSet.Extensions;
using WildGrowth.Domain.Entities.Tables;
using WildGrowth.Persistence;

namespace WildGrowth.Repositories.Tables;

/// <summary>
///     Repository for the <see cref="UserCharacterRelation"/> entity.
/// </summary>
public class UserCharacterRelationRepository : IUserCharacterRelationRepository
{
    private readonly ITableSet<UserCharacterRelation> _userCharacterRelations;

    public UserCharacterRelationRepository(ITableContext context)
    {
        _userCharacterRelations = context.UserCharacterRelations ?? throw new ArgumentNullException(nameof(context));
    }

    /// <inheritdoc />
    public async Task<UserCharacterRelation?> GetAsync(Guid userId, Guid characterId, CancellationToken cancellationToken = default)
        => await _userCharacterRelations
            .FindAsync(userId.ToString(), characterId.ToString(), cancellationToken);

    /// <inheritdoc />
    public async Task<UserCharacterRelation[]> ListByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        => await _userCharacterRelations
            .AsQueryable()
            .Where(nameof(UserCharacterRelation.PartitionKey), userId.ToString())
            .ToArrayAsync(cancellationToken);

    /// <inheritdoc />
    public void Create(UserCharacterRelation userCharacter)
        => _userCharacterRelations.Create(userCharacter);
}
