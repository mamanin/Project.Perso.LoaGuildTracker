using WildGrowth.Application.Models.Responses;
using WildGrowth.Domain.Entities.Configurations;

namespace WildGrowth.Repositories.Configurations;

/// <summary>
///     Repository for the <see cref="Raid"/> entity.
/// </summary>
public interface IRaidRepository
{
    /// <summary>
    ///     Check if a <see cref="Raid"/> entity exists by its <see cref="Raid.Type"/>.
    /// </summary>
    /// <param name="raidType"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<bool> ExistsAsync(string raidType, CancellationToken cancellationToken = default);
    
    /// <summary>
    ///     Get all <see cref="Raid"/> entities.
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<ConfigurationListResponse<RaidResponse>> GetAllAsync(CancellationToken cancellationToken = default);
}
