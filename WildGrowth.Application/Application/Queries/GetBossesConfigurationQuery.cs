using FluentValidation;
using WildGrowth.Application.Contexts;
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
    public GetRaidsConfigurationQueryHandler(IApplicationContext applicationContext)
    {
        var t = applicationContext.Raids;
        var l = t;
    }

    public async Task<ConfigurationListResponse<RaidResponse>> HandleAsync(GetRaidsConfigurationQuery query, CancellationToken cancellationToken)
    {
        await Task.Delay(1, cancellationToken);
        return new ConfigurationListResponse<RaidResponse>();
    }
}