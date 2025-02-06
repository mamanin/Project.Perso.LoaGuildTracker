using WildGrowth.AccessManagement.Configurations;
using WildGrowth.AccessManagement.Types;
using WildGrowth.AccessManagement.Utils;
using WildGrowth.Repositories.Tables;

namespace WildGrowth.AccessManagement.Services;

/// <summary>
///     Interface for authentication service.
/// </summary>
public interface IAuthenticationService
{
    /// <summary>
    ///     Check if user has access using the given path.
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="path"></param>
    /// <param name="permissions"></param>
    /// <param name="actionType"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<bool> HasAccessAsync(Guid userId, string? path, string[] permissions, ActionType actionType, CancellationToken cancellationToken = default);
}

/// <summary>
///     Service to verify user access.
/// </summary>
public class AuthenticationService : IAuthenticationService
{
    private readonly IUserAccessRoleRepository _userAccessRoleRepository;

    public AuthenticationService(IUserAccessRoleRepository userAccessRoleRepository)
    {
        _userAccessRoleRepository = userAccessRoleRepository ?? throw new ArgumentNullException(nameof(userAccessRoleRepository));
    }

    /// <inheritdoc />
    public async Task<bool> HasAccessAsync(Guid userId, string? path, string[] permissions, ActionType actionType, CancellationToken cancellationToken = default)
    {
        var userAccessRoles = await _userAccessRoleRepository
            .GetUserAccessRolesAsync(
                userId,
                RegexUtil
                    .PathRegex()
                    .Matches(path ?? string.Empty)
                    .Select((_, index) =>
                        ("/" + string
                            .Join("/",
                                RegexUtil
                                    .PathRegex()
                                    .Matches(path ?? string.Empty)
                                    .Take(index + 1)
                                    .Select(m => m.Value)))
                        .Replace("/", "%2F"))
                    .ToArray(),
                cancellationToken);

        return permissions
            .All(permission => userAccessRoles
                .SelectMany(uar => uar.Roles)
                .Any(role =>
                    RolesPermissionsConfiguration
                        .RolesPermissionsDefinition
                        .TryGetValue(role, out var rolePermissions)
                    && rolePermissions
                        .TryGetValue(permission, out var permissionTypes)
                    && permissionTypes
                        .Any(type => type == actionType)
                )
            );
    }
}
