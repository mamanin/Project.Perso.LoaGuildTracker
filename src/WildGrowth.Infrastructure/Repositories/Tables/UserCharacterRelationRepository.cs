using Microsoft.Extensions.Options;
using WildGrowth.Application.Persistence;
using WildGrowth.Application.Repositories.Tables;
using WildGrowth.Domain.Domain.Entities.Tables;
using WildGrowth.Infrastructure.Options;
using WildGrowth.Infrastructure.Repositories.Tables.Abstractions;
using WildGrowth.Infrastructure.Repositories.Tables.Clients;

namespace WildGrowth.Infrastructure.Repositories.Tables;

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
        => await GetByPartitionKeyAsync(userId.ToString(), cancellationToken)
            .ToArrayAsync(cancellationToken);

    /// <inheritdoc />
    public new Task CreateAsync(UserCharacterRelation userCharacter, CancellationToken cancellationToken = default)
        => base.CreateAsync(userCharacter, cancellationToken);
}
