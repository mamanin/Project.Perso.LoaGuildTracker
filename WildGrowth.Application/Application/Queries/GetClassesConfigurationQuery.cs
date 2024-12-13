using FluentValidation;
using WildGrowth.Application.Repositories.Configurations;
using WildGrowth.Application.Responses;
using WildGrowth.Application.Services;

namespace WildGrowth.Application.Application.Queries;

/// <summary>
///     Get classes configuration query.
/// </summary>
public class GetClassesConfigurationQuery : IQuery<ConfigurationListResponse<ClassResponse>>;

/// <summary>
///     Validator for <see cref="GetClassesConfigurationQuery" />.
/// </summary>
public class GetClassesConfigurationQueryValidator : AbstractValidator<GetClassesConfigurationQuery>;

/// <summary>
///    Handler for <see cref="GetClassesConfigurationQuery" />.
/// </summary>
public class GetClassesConfigurationQueryHandler : IQueryHandler<GetClassesConfigurationQuery, ConfigurationListResponse<ClassResponse>>
{
    private readonly IClassRepository _classRepository;

    public GetClassesConfigurationQueryHandler(IClassRepository classRepository)
    {
        _classRepository = classRepository;
    }

    public Task<ConfigurationListResponse<ClassResponse>> HandleAsync(GetClassesConfigurationQuery query, CancellationToken cancellationToken = default)
        => _classRepository.GetAllAsync(cancellationToken);
}
