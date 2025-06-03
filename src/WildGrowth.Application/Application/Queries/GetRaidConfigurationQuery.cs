using FluentValidation;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Core.Mediator;
using WildGrowth.Core.Mediator.Abstractions;
using WildGrowth.Repositories.Configurations;

namespace WildGrowth.Application.Queries;

/// <summary>
///     Query to get the configuration of raids.
/// </summary>
public class GetRaidsConfigurationQuery : IQuery<ConfigurationListResponse<RaidResponse>>;

/// <summary>
///     Validator for the <see cref="GetRaidsConfigurationQuery" />.
/// </summary>
public class GetRaidsConfigurationQueryValidator : AbstractValidator<GetRaidsConfigurationQuery>;

/// <summary>
///     Handler for the <see cref="GetRaidsConfigurationQuery" />.
/// </summary>
public class GetRaidsConfigurationQueryHandler : IQueryHandler<GetRaidsConfigurationQuery, ConfigurationListResponse<RaidResponse>>
{
    private readonly IRaidRepository _raidRepository;

    public GetRaidsConfigurationQueryHandler(IRaidRepository raidRepository)
    {
        _raidRepository = raidRepository ?? throw new ArgumentNullException(nameof(raidRepository));
    }

    /// <inheritdoc />
    public Task<ConfigurationListResponse<RaidResponse>> HandleAsync(GetRaidsConfigurationQuery query, CancellationToken cancellationToken = default)
        => _raidRepository
            .ListAsync(cancellationToken);
}
