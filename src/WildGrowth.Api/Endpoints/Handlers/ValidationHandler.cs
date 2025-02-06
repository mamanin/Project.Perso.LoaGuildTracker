using FluentValidation;
using WildGrowth.Extensions;

namespace WildGrowth.Endpoints.Handlers;

/// <summary>
///     Validation filter using FluentValidation <see cref="IValidator{T}" />.
///     Must be used at the endpoint definition level.
/// </summary>
/// <typeparam name="T"></typeparam>
public class ValidationHandler<T> : IEndpointFilter where T : class
{
    private readonly IValidator<T> _validator;

    /// <summary>
    ///     Obtain an instance of <see cref="IValidator{T}" />.
    /// </summary>
    /// <param name="validator"></param>
    public ValidationHandler(IValidator<T> validator)
    {
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
    }

    /// <inheritdoc />
    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next)
    {
        if (context.Arguments.SingleOrDefault(a => a?.GetType() == typeof(T)) is not T objectToValidate)
            return ProblemDetailsResultsExtension.BadRequest("Unable to validate the parameters.");

        var validationResult = await _validator.ValidateAsync(objectToValidate);

        if (!validationResult.IsValid)
            return ProblemDetailsResultsExtension.BadRequest(validationResult);

        return await next(context);
    }
}

/// <summary>
///     Validator handler extensions for <see cref="RouteHandlerBuilder" />.
/// </summary>
public static class ValidationHandlerRouteHandlerBuilderExtensions
{
    /// <summary>
    ///     Register a validator for the given type and annotate the endpoint to produce a validation result (HTTP 400).
    /// </summary>
    public static RouteHandlerBuilder Validate<T>(this RouteHandlerBuilder builder) where T : class
    {
        builder.AddEndpointFilter<ValidationHandler<T>>();
        return builder;
    }
}
