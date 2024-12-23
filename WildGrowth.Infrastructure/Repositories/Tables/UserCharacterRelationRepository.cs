using Microsoft.Extensions.Options;
using WildGrowth.Application.Contexts;
using WildGrowth.Application.Repositories.Tables;
using WildGrowth.Domain.Entities.Tables;
using WildGrowth.Infrastructure.Clients;
using WildGrowth.Infrastructure.Options;
using WildGrowth.Infrastructure.Repositories.Tables.Abstrations;

namespace WildGrowth.Infrastructure.Repositories.Tables;

/// <summary>
///     Represents a repository for a <see cref="UserCharacterRelation"/>.
/// </summary>
public class UserCharacterRelationRepository : TableStorageRepository<UserCharacterRelation>, IUserCharacterRelationRepository
{
    public UserCharacterRelationRepository(ITableContext context, NotifyingTableServiceClient serviceClient, IOptions<TableStorageOptions> options)
        : base(context, serviceClient, options.Value.UserCharacterTableName) { }

    /// <inheritdoc />
    public Task<bool> HasRelationAsync(Guid partitionKey, Guid rowKey)
        => CheckIfExistsAsync(partitionKey.ToString(), rowKey.ToString());

    /// <inheritdoc />
    public async Task<UserCharacterRelation[]> GetByUserId(Guid userId, CancellationToken cancellationToken)
        => await GetByPartitionAsync(userId.ToString(), cancellationToken)
            .ToArrayAsync(cancellationToken);

    /// <inheritdoc />
    public new Task CreateAsync(UserCharacterRelation userCharacter, CancellationToken cancellationToken = default)
        => base.CreateAsync(userCharacter, cancellationToken);
}
