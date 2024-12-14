using FluentValidation;
using WildGrowth.Application.Application.Models.Responses;
using WildGrowth.Application.Repositories.Configurations;
using WildGrowth.Application.Services;

namespace WildGrowth.Application.Application.Queries;

/// <summary>
///     Query to get the configuration of raids.
/// </summary>
public class GetRaidsConfigurationQuery : IQuery<ConfigurationListResponse<RaidResponse>>;

/// <summary>
///     Validator for the <see cref="GetRaidsConfigurationQuery"/>.
/// </summary>
public class GetRaidsConfigurationQueryValidator : AbstractValidator<GetRaidsConfigurationQuery>;

/// <summary>
///     Handler for the <see cref="GetRaidsConfigurationQuery"/>.
/// </summary>
public class GetRaidsConfigurationQueryHandler : IQueryHandler<GetRaidsConfigurationQuery, ConfigurationListResponse<RaidResponse>>
{
    private readonly IRaidRepository _raidRepository;

    public GetRaidsConfigurationQueryHandler(IRaidRepository raidRepository)
    {
        _raidRepository = raidRepository;
    }

    /// <inheritdoc />
    public Task<ConfigurationListResponse<RaidResponse>> HandleAsync(GetRaidsConfigurationQuery query, CancellationToken cancellationToken = default)
        => _raidRepository.GetAllAsync(cancellationToken);
}
