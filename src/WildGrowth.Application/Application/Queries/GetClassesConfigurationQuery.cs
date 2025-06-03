using FluentValidation;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Core.Mediator;
using WildGrowth.Core.Mediator.Abstractions;
using WildGrowth.Repositories.Configurations;

namespace WildGrowth.Application.Queries;

/// <summary>
///     Query to get the configuration of classes.
/// </summary>
public class GetClassesConfigurationQuery : IQuery<ConfigurationListResponse<ClassResponse>>;

/// <summary>
///     Validator for the <see cref="GetClassesConfigurationQuery" />.
/// </summary>
public class GetClassesConfigurationQueryValidator : AbstractValidator<GetClassesConfigurationQuery>;

/// <summary>
///     Handler for the <see cref="GetClassesConfigurationQuery" />.
/// </summary>
public class GetClassesConfigurationQueryHandler : IQueryHandler<GetClassesConfigurationQuery, ConfigurationListResponse<ClassResponse>>
{
    private readonly IClassRepository _classRepository;

    public GetClassesConfigurationQueryHandler(IClassRepository classRepository)
    {
        _classRepository = classRepository ?? throw new ArgumentNullException(nameof(classRepository));
    }

    /// <inheritdoc />
    public Task<ConfigurationListResponse<ClassResponse>> HandleAsync(GetClassesConfigurationQuery query, CancellationToken cancellationToken = default)
        => _classRepository
            .ListAsync(cancellationToken);
}
