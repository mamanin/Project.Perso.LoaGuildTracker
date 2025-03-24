using Azure.Data.Tables;
using WildGrowth.Domain.Entities.Tables;
using WildGrowth.Infrastructure.Models;
using WildGrowth.Persistence;
using WildGrowth.Repositories.Tables.Abstractions;
using WildGrowth.Repositories.Tables.Clients;

namespace WildGrowth.Repositories.Tables;

/// <summary>
///     Repository for the <see cref="UserAccessRole"/> entity.
/// </summary>
public class UserAccessRoleRepository : BaseTableRepository, IUserAccessRoleRepository
{
    private readonly ITableSet<UserAccessRole> _client;
    
    public UserAccessRoleRepository(ITableContext context)
    {
        _client = context.UserAccessRoles;
    }

    /// <inheritdoc />
    public async Task<UserAccessRole[]> GetUserAccessRolesAsync(Guid userId, string[] paths, CancellationToken cancellationToken = default)
        => await _client
            .QueryAsync(
                CreateQueryFilter(filter => filter
                    .Where(nameof(UserAccessRole.PartitionKey), userId.ToString())
                    .And()
                    .Any(paths, path => TableFilter.WhereQuery(nameof(UserAccessRole.RowKey), path))),
                cancellationToken)
            .ToArrayAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<UserAccessRole[]> GetUserAccessRolesWithBaseAsync(Guid userId, string[] paths, CancellationToken cancellationToken = default)
        => await _client
            .QueryAsync(
                CreateQueryFilter(filter => filter
                    .Where(nameof(UserAccessRole.PartitionKey), userId.ToString())
                    .And()
                    .Any(paths, path => TableFilter.StartWithQuery(nameof(UserAccessRole.RowKey), path))),
                cancellationToken)
            .ToArrayAsync(cancellationToken);

    /// <inheritdoc />
    public void CreateMany(UserAccessRole[] userAccessRoles)
        => _client.RegisterActions(TableTransactionActionType.UpsertReplace, userAccessRoles);

    /// <inheritdoc />
    public void RemoveMany(UserAccessRole[] userAccessRoles)
        => _client.RegisterActions(TableTransactionActionType.Delete, userAccessRoles);
}
