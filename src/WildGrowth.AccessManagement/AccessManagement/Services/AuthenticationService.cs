using WildGrowth.AccessManagement.Types;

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
    /// <exception cref="NotImplementedException"></exception>
    Task<bool> HasAccessAsync(Guid userId, string? path, string[] permissions, ActionType actionType, CancellationToken cancellationToken = default);
}

/// <summary>
///     Service to verify user access.
/// </summary>
public class AuthenticationService : IAuthenticationService
{
    /// <inheritdoc />
    public Task<bool> HasAccessAsync(Guid userId, string? path, string[] permissions, ActionType actionType, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
