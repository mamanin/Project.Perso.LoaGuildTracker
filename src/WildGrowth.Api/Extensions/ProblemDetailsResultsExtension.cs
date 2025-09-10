using FluentValidation.Results;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace WildGrowth.Extensions;

/// <summary>
///     Factory uniformising error results with <see cref="ProblemDetails"/> standard.
///     https://www.rfc-editor.org/rfc/rfc7807
/// </summary>
public static class ProblemDetailsResultsExtension
{
    /// <summary>
    ///     Build a server error response result.
    /// </summary>
    /// <param name="detail"></param>
    /// <returns></returns>
    public static ProblemHttpResult ServerError(string detail)
        => TypedResults.Problem(
            BuildProblemDetails(
                StatusCodes.Status500InternalServerError,
                "https://datatracker.ietf.org/html/rfc7231#section-6.5.4",
                "InternalServerError",
                detail)
        );

    /// <summary>
    ///     Build a not found response result.
    /// </summary>
    /// <param name="detail"></param>
    /// <returns></returns>
    public static ProblemHttpResult NotFound(string detail)
        => TypedResults.Problem(
            BuildProblemDetails(
                StatusCodes.Status404NotFound,
                "https://www.rfc-editor.org/rfc/rfc7231#section-6.5.4",
                "NotFound",
                detail)
        );

    /// <summary>
    ///     Build a conflict response result.
    /// </summary>
    /// <returns></returns>
    public static ProblemHttpResult Conflict(string message)
        => TypedResults.Problem(
            BuildProblemDetails(
                StatusCodes.Status409Conflict,
                "https://www.rfc-editor.org/rfc/rfc7231#section-6.5.8",
                "Conflict",
                message)
        );

    /// <summary>
    ///     Build a <see cref="ProblemDetails"/> object for BadRequest purpose.
    /// </summary>
    /// <param name="message"></param>
    /// <returns></returns>
    public static ProblemHttpResult BadGateway(string message)
        => TypedResults.Problem(
            BuildProblemDetails(
                StatusCodes.Status502BadGateway,
                "https://www.rfc-editor.org/rfc/rfc7231#section-6.6.3",
                "BadGateway",
                message)
        );

    /// <summary>
    ///     Build a unauthorized response result.
    /// </summary>
    /// <returns></returns>
    public static ProblemHttpResult Unauthorized()
        => TypedResults.Problem(
            BuildProblemDetails(
                StatusCodes.Status401Unauthorized,
                "https://www.rfc-editor.org/rfc/rfc7231#section-3.1",
                "Unauthorized",
                "You are not authorized to perform this action.")
        );

    /// <summary>
    ///     Build a forbidden response result.
    /// </summary>
    /// <returns></returns>
    public static ProblemHttpResult Forbidden()
        => TypedResults.Problem(
            BuildProblemDetails(
                StatusCodes.Status403Forbidden,
                "https://www.rfc-editor.org/rfc/rfc7231#section-6.5.3",
                "Forbidden",
                "You must provide authentication to perform this action.")
        );

    /// <summary>
    ///     Build a bad request response result from the given <see cref="ValidationResult"/>.
    /// </summary>
    /// <param name="validationResult"></param>
    /// <returns></returns>
    public static ProblemHttpResult BadRequest(ValidationResult validationResult)
    {
        var problemDetails = BuildBadRequestResponse("The request seems malformed.");
        problemDetails.Extensions.Add(
            "errors",
            validationResult
                .Errors
                .Select(e => new
                    {
                        Property = e.PropertyName,
                        Message = e.ErrorMessage,
                        e.Severity,
                        Code = e.ErrorCode
                    }
                )
        );
        return TypedResults.Problem(problemDetails);
    }

    /// <summary>
    ///     Build a bad request response result.
    /// </summary>
    /// <param name="message"></param>
    /// <returns></returns>
    public static ProblemHttpResult BadRequest(string message)
        => TypedResults.Problem(BuildBadRequestResponse(message));

    /// <summary>
    ///     Build a <see cref="ProblemDetails"/> object for BadRequest purpose.
    /// </summary>
    /// <param name="message"></param>
    /// <returns></returns>
    private static ProblemDetails BuildBadRequestResponse(string message)
        => BuildProblemDetails(
            StatusCodes.Status400BadRequest,
            "https://datatracker.ietf.org/html/rfc7231#section-6.5.1",
            "BadRequest",
            message
        );

    /// <summary>
    ///     Build a generic <see cref="ProblemDetails"/> from the given parameters.
    /// </summary>
    /// <param name="status"></param>
    /// <param name="type"></param>
    /// <param name="tittle"></param>
    /// <param name="detail"></param>
    /// <returns></returns>
    private static ProblemDetails BuildProblemDetails(int status, string type, string tittle, string detail)
        => new()
        {
            Status = status,
            Type = type,
            Title = tittle,
            Detail = detail
        };
}
