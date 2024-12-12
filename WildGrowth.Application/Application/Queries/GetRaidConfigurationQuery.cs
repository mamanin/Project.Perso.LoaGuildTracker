using FluentValidation;
using WildGrowth.Application.Repositories.Configurations;
using WildGrowth.Application.Responses;
using WildGrowth.Application.Services;

namespace WildGrowth.Application.Application.Queries;

/// <summary>
///     Get raids configuration query.
/// </summary>
public class GetRaidsConfigurationQuery : IQuery<ConfigurationListResponse<RaidResponse>>;

/// <summary>
///     Validator for <see cref="GetRaidsConfigurationQuery" />.
/// </summary>
public class GetRaidsConfigurationQueryValidator : AbstractValidator<GetRaidsConfigurationQuery>;

/// <summary>
///    Handler for <see cref="GetRaidsConfigurationQuery" />.
/// </summary>
public class GetRaidsConfigurationQueryHandler : IQueryHandler<GetRaidsConfigurationQuery, ConfigurationListResponse<RaidResponse>>
{
    private readonly IRaidRepository _raidRepository;

    public GetRaidsConfigurationQueryHandler(IRaidRepository raidRepository)
    {
        _raidRepository = raidRepository;
    }

    public Task<ConfigurationListResponse<RaidResponse>> HandleAsync(GetRaidsConfigurationQuery query, CancellationToken cancellationToken = default)
        => _raidRepository.GetAllAsync(cancellationToken);
}
