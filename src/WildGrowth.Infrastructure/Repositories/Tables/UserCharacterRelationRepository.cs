using Microsoft.Extensions.Options;
using WildGrowth.Application.Contexts;
using WildGrowth.Application.Repositories.Tables;
using WildGrowth.Domain.Entities.Tables;
using WildGrowth.Infrastructure.Clients;
using WildGrowth.Infrastructure.Options;
using WildGrowth.Infrastructure.Repositories.Tables.Abstractions;

namespace WildGrowth.Infrastructure.Repositories.Tables;

/// <summary>
///     Repository for the <see cref="UserCharacterRelation"/> entity.
/// </summary>
public class UserCharacterRelationRepository : TableStorageRepository<UserCharacterRelation>, IUserCharacterRelationRepository
{
    public UserCharacterRelationRepository(ITableContext context, NotifyingTableServiceClient serviceClient, IOptions<TableStorageOptions> options)
        : base(context, serviceClient, options.Value.UserCharacterTableName) { }

    /// <inheritdoc />
    public Task<bool> HasRelationAsync(Guid partitionKey, Guid rowKey, CancellationToken cancellationToken = default)
        => CheckIfExistsAsync(partitionKey.ToString(), rowKey.ToString(), cancellationToken);

    /// <inheritdoc />
    public async Task<UserCharacterRelation?> GetAsync(Guid partitionKey, Guid rowKey, CancellationToken cancellationToken = default)
        => await base.GetAsync(partitionKey.ToString(), rowKey.ToString(), cancellationToken);

    /// <inheritdoc />
    public async Task<UserCharacterRelation[]> GetPartitionAsync(Guid userId, CancellationToken cancellationToken = default)
        => await GetByPartitionKeyAsync(userId.ToString(), cancellationToken)
            .ToArrayAsync(cancellationToken);

    /// <inheritdoc />
    public new Task CreateAsync(UserCharacterRelation userCharacter, CancellationToken cancellationToken = default)
        => base.CreateAsync(userCharacter, cancellationToken);
}
