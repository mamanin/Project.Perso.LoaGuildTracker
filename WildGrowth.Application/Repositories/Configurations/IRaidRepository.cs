using WildGrowth.Application.Application.Models.Responses;
using WildGrowth.Domain.Entities.Configurations;

namespace WildGrowth.Application.Repositories.Configurations;

/// <summary>
///     Repository for the <see cref="Raid"/> entity.
/// </summary>
public interface IRaidRepository
{
    /// <summary>
    ///     Get all <see cref="Raid"/> entities.
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<ConfigurationListResponse<RaidResponse>> GetAllAsync(CancellationToken cancellationToken = default);
}
