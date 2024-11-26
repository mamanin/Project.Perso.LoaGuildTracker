using FluentValidation;
using WildGrowth.Client.Results;

namespace WildGrowth.Client.Extensions;

/// <summary>
///     Validation filter using FluentValidation <see cref="IValidator{T}" />.
///     Must be used at the endpoint definition level.
/// </summary>
/// <typeparam name="T"></typeparam>
public class ValidationFilterExtension<T> : IEndpointFilter where T : class
{
    private readonly IValidator<T> _validator;

    /// <summary>
    ///     Obtain an instance of <see cref="IValidator{T}" />
    /// </summary>
    /// <param name="validator"></param>
    public ValidationFilterExtension(IValidator<T> validator)
    {
        _validator = validator;
    }

    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next)
    {
        if (context.Arguments.SingleOrDefault(a => a?.GetType() == typeof(T)) is not T objectToValidate)
            return ProblemDetailsResults.BadRequest("Unable to validate the parameters.");

        var validationResult = await _validator.ValidateAsync(objectToValidate);
        
        if (!validationResult.IsValid) 
            return ProblemDetailsResults.BadRequest(validationResult);

        return await next(context);
    }
}