using WildGrowth.Application.Application.Models.Responses;
using WildGrowth.Domain.Entities.Configurations;

namespace WildGrowth.Application.Repositories.Configurations;

/// <summary>
///     Repository for the <see cref="Class"/> entity.
/// </summary>
public interface IClassRepository
{
    /// <summary>
    ///     Get all <see cref="Class"/> entities.
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<ConfigurationListResponse<ClassResponse>> GetAllAsync(CancellationToken cancellationToken = default);
}
