using Microsoft.Extensions.Options;
using WildGrowth.Domain.Entities.Tables;
using WildGrowth.Options;
using WildGrowth.Persistence;
using WildGrowth.Repositories.Tables.Abstractions;
using WildGrowth.Repositories.Tables.Clients;
using WildGrowth.Repositories.Tables.Extensions;

namespace WildGrowth.Repositories.Tables;

/// <summary>
///     Repository for the <see cref="UserCharacterRelation"/> entity.
/// </summary>
public class UserCharacterRelationRepository : TableStorageRepository<UserCharacterRelation>, IUserCharacterRelationRepository
{
    public UserCharacterRelationRepository(ITableContext context, NotifyingTableServiceClient serviceClient, IOptions<TableStorageOptions> options)
        : base(context, serviceClient, options.Value.UserCharacterTableName) { }

    /// <inheritdoc />
    public async Task<UserCharacterRelation?> GetAsync(Guid userId, Guid characterId, CancellationToken cancellationToken = default)
        => await base.GetAsync(userId.ToString(), characterId.ToString(), cancellationToken);

    /// <inheritdoc />
    public async Task<UserCharacterRelation[]> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        => await QueryAsync(
                TableQueryFilterExtensions.TableQueryFilter
                    .WithPartitionKey(userId.ToString()),
                cancellationToken)
            .ToArrayAsync(cancellationToken);

    /// <inheritdoc />
    public new Task CreateAsync(UserCharacterRelation userCharacter, CancellationToken cancellationToken = default)
        => base.CreateAsync(userCharacter, cancellationToken);
}
