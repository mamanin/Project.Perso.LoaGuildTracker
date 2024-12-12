using WildGrowth.Application.Responses;
using WildGrowth.Domain.Entities.Configurations;

namespace WildGrowth.Application.Repositories.Configurations;

public interface IRaidRepository
{
    Task<ConfigurationListResponse<RaidResponse>> GetAllAsync(CancellationToken cancellationToken = default);
}
