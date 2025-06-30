using WildGrowth.Domain.Entities.Tables;

namespace WildGrowth.Repositories.Tables;

/// <summary>
///     Repository for a <see cref="UserAccessRole"/>.
/// </summary>
public interface IUserAccessRoleRepository
{
    /// <summary>
    ///     Gets a list of <see cref="UserAccessRole"/> by its <see cref="UserAccessRole.UserId"/> for a given list of
    ///     <see cref="UserAccessRole.Path"/>.
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="paths"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<UserAccessRole[]> GetUserAccessRolesAsync(Guid userId, IEnumerable<string> paths, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Gets a list of <see cref="UserAccessRole"/> by its <see cref="UserAccessRole.UserId"/> starting with a given list
    ///     of <see cref="UserAccessRole.Path"/>.
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="paths"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<UserAccessRole[]> GetUserAccessRolesWithBaseAsync(Guid userId, IEnumerable<string> paths, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Creates multiple <see cref="UserAccessRole"/>.
    /// </summary>
    /// <param name="userAccessRoles"></param>
    /// <returns></returns>
    void CreateMany(IEnumerable<UserAccessRole> userAccessRoles);

    /// <summary>
    ///     Remove multiple <see cref="UserAccessRole"/>.
    /// </summary>
    /// <param name="userAccessRoles"></param>
    /// <returns></returns>
    void RemoveMany(IEnumerable<UserAccessRole> userAccessRoles);
}
