using Azure.Data.Tables;
using WildGrowth.Core.TableSet.Abstractions;
using WildGrowth.Core.TableSet.Extensions;
using WildGrowth.Core.TableSet.Models;
using WildGrowth.Core.TableSet.Models.Types;
using WildGrowth.Domain.Entities.Tables;
using WildGrowth.Persistence;

namespace WildGrowth.Repositories.Tables;

/// <summary>
///     Repository for the <see cref="UserAccessRole"/> entity.
/// </summary>
public class UserAccessRoleRepository : IUserAccessRoleRepository
{
    private readonly ITableSet<UserAccessRole> _userAccessRoles;

    public UserAccessRoleRepository(ITableContext context)
    {
        _userAccessRoles = context.UserAccessRoles ?? throw new ArgumentNullException(nameof(context));
    }

    /// <inheritdoc />
    public async Task<UserAccessRole[]> GetUserAccessRolesAsync(Guid userId, IEnumerable<string> paths, CancellationToken cancellationToken = default)
        => await _userAccessRoles
            .AsQueryable()
            .Where(nameof(UserAccessRole.PartitionKey), userId.ToString())
            .WhereAny(paths, (filter, path) => filter.Where(nameof(UserAccessRole.RowKey), path))
            .ToArrayAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<UserAccessRole[]> GetUserAccessRolesWithBaseAsync(Guid userId, IEnumerable<string> paths, CancellationToken cancellationToken = default)
        => await _userAccessRoles
            .AsQueryable()
            .Where(nameof(UserAccessRole.PartitionKey), userId.ToString())
            .WhereAny(paths,
                (filter, path) => filter
                    .Where(nameof(UserAccessRole.RowKey), path, comparisonType: QueryFilterComparisonsType.GreaterThanOrEqual)
                    .Where(nameof(UserAccessRole.RowKey), path[..^1] + path[^1] + 1, comparisonType: QueryFilterComparisonsType.LessThan))
            .ToArrayAsync(cancellationToken);

    /// <inheritdoc />
    public void CreateMany(IEnumerable<UserAccessRole> userAccessRoles)
        => _userAccessRoles.RegisterActions(TableTransactionActionType.UpsertReplace, userAccessRoles);

    /// <inheritdoc />
    public void RemoveMany(IEnumerable<UserAccessRole> userAccessRoles)
        => _userAccessRoles.RegisterActions(TableTransactionActionType.Delete, userAccessRoles);
}
