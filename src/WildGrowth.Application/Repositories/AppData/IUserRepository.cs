using WildGrowth.Application.Models.Responses;
using WildGrowth.Domain.Entities.AppData;

namespace WildGrowth.Repositories.AppData;

/// <summary>
///     Interface for the <see cref="User"/> entity.
/// </summary>
public interface IUserRepository
{
    /// <summary>
    ///     Get a <see cref="User"/> entity by its id.
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<UserResponse?> GetAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Create a new <see cref="User"/> entity.
    /// </summary>
    /// <param name="user"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<UserResponse> CreateAsync(User user, CancellationToken cancellationToken = default);
}
