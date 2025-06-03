using WildGrowth.Application.Models.Responses;
using WildGrowth.Domain.Entities.Configurations;

namespace WildGrowth.Repositories.Configurations;

/// <summary>
///     Repository for the <see cref="Class" /> entity.
/// </summary>
public interface IClassRepository
{
    /// <summary>
    ///     Check if a <see cref="Class" /> entity exists by its <see cref="Class.Type" />.
    /// </summary>
    /// <param name="classType"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<bool> ExistsAsync(string classType, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Get all <see cref="Class" /> entities.
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<ConfigurationListResponse<ClassResponse>> ListAsync(CancellationToken cancellationToken = default);
}
