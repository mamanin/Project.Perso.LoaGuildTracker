using WildGrowth.Application.Responses;

namespace WildGrowth.Application.Repositories.Configurations;

public interface IClassRepository
{
    Task<ConfigurationListResponse<ClassResponse>> GetAllAsync(CancellationToken cancellationToken = default);
}
