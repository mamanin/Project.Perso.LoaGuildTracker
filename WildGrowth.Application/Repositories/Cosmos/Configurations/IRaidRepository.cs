using WildGrowth.Application.Responses;
using WildGrowth.Domain.Entities.Configurations;

namespace WildGrowth.Application.Repositories.Cosmos.Configurations;

public interface IRaidRepository
{
    Task<Raid> GetAsync(string type, CancellationToken cancellationToken = default);

    Task<ConfigurationListResponse<RaidResponse>> GetAllAsync(CancellationToken cancellationToken = default);
}