using WildGrowth.Core.TableSet.Abstractions;
using WildGrowth.Domain.Entities.Tables;
using WildGrowth.Persistence;
using WildGrowth.Repositories.Tables.Abstractions;

namespace WildGrowth.Repositories.Tables;

/// <summary>
///     Repository for the <see cref="UserCharacterRelation"/> entity.
/// </summary>
public class UserCharacterRelationRepository : BaseTableRepository, IUserCharacterRelationRepository
{
    private readonly ITableSet<UserCharacterRelation> _client;

    public UserCharacterRelationRepository(ITableContext context)
    {
        _client = context.UserCharacterRelations ?? throw new ArgumentNullException(nameof(context));
    }

    /// <inheritdoc />
    public async Task<UserCharacterRelation?> GetAsync(Guid userId, Guid characterId, CancellationToken cancellationToken = default)
        => await _client.GetAsync(userId.ToString(), characterId.ToString(), cancellationToken);

    /// <inheritdoc />
    public async Task<UserCharacterRelation[]> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        => await _client
            .QueryAsync(
                CreateQueryFilter(filter => filter.Where(nameof(UserCharacterRelation.PartitionKey), userId.ToString())),
                cancellationToken)
            .ToArrayAsync(cancellationToken);

    /// <inheritdoc />
    public void Create(UserCharacterRelation userCharacter)
        => _client.Create(userCharacter);
}
