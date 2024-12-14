using FluentValidation;
using WildGrowth.Application.Application.Models.Responses;
using WildGrowth.Application.Repositories.Configurations;
using WildGrowth.Application.Services;

namespace WildGrowth.Application.Application.Queries;

/// <summary>
///     Query to get the configuration of classes.
/// </summary>
public class GetClassesConfigurationQuery : IQuery<ConfigurationListResponse<ClassResponse>>;

/// <summary>
///     Validator for the <see cref="GetClassesConfigurationQuery"/>.
/// </summary>
public class GetClassesConfigurationQueryValidator : AbstractValidator<GetClassesConfigurationQuery>;

/// <summary>
///     Handler for the <see cref="GetClassesConfigurationQuery"/>.
/// </summary>
public class GetClassesConfigurationQueryHandler : IQueryHandler<GetClassesConfigurationQuery, ConfigurationListResponse<ClassResponse>>
{
    private readonly IClassRepository _classRepository;

    public GetClassesConfigurationQueryHandler(IClassRepository classRepository)
    {
        _classRepository = classRepository;
    }

    /// <inheritdoc />
    public Task<ConfigurationListResponse<ClassResponse>> HandleAsync(GetClassesConfigurationQuery query, CancellationToken cancellationToken = default)
        => _classRepository.GetAllAsync(cancellationToken);
}
