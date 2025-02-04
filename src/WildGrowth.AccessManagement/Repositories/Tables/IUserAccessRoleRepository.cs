using WildGrowth.Domain.Entities.Tables;

namespace WildGrowth.Repositories.Tables;

/// <summary>
///     Represents a repository for a <see cref="UserAccessRole"/>.
/// </summary>
public interface IUserAccessRoleRepository
{
    /// <summary>
    ///     Gets a list of <see cref="UserAccessRole"/> by its <see cref="UserAccessRole.UserId"/> for a given list of <see cref="UserAccessRole.Path"/>.
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="paths"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<UserAccessRole[]> GetUserAccessRolesAsync(Guid userId, string[] paths, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Gets a list of <see cref="UserAccessRole"/> by its <see cref="UserAccessRole.UserId"/> starting with a given list of <see cref="UserAccessRole.Path"/>.
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="paths"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<UserAccessRole[]> GetUserAccessRolesWithBaseAsync(Guid userId, string[] paths, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Creates multiple <see cref="UserAccessRole"/>.
    /// </summary>
    /// <param name="userAccessRoles"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task CreateManyAsync(UserAccessRole[] userAccessRoles, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Remove multiple <see cref="UserAccessRole"/>.
    /// </summary>
    /// <param name="userAccessRoles"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task RemoveManyAsync(UserAccessRole[] userAccessRoles, CancellationToken cancellationToken = default);
}
