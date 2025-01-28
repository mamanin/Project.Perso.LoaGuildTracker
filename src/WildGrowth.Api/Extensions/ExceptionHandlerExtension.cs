using System.ComponentModel.DataAnnotations;
using System.Net.Mime;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http.HttpResults;
using WildGrowth.Application.Application.Models.Exceptions;

namespace WildGrowth.Api.Extensions;

/// <summary>
///     Exception handler to adapt the HTTP response.
/// </summary>
public class ExceptionHandlerExtension : IExceptionHandler
{
    private readonly ILogger<ExceptionHandlerExtension> _logger;

    /// <summary>
    ///     Obtain a new instance of <see cref="ExceptionHandlerExtension" />
    /// </summary>
    /// <param name="logger"></param>
    public ExceptionHandlerExtension(ILogger<ExceptionHandlerExtension> logger)
    {
        _logger = logger;
    }

    /// <summary>
    ///     Handle the request catching any non-catched exception.
    /// </summary>
    /// <param name="httpContext"></param>
    /// <param name="exception"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken = default)
    {
        await SetContextResponseAsync(
            httpContext,
            BuildResponse(exception),
            cancellationToken
        );

        return true;
    }

    /// <summary>
    ///     Clear and set the current response with new status and description fields.
    /// </summary>
    /// <param name="context">Current HTTP context</param>
    /// <param name="response"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    private static Task SetContextResponseAsync(
        HttpContext context,
        ProblemHttpResult response,
        CancellationToken cancellationToken = default)
    {
        context.Response.Clear();
        context.Response.StatusCode = response.StatusCode;
        context.Response.ContentType = MediaTypeNames.Application.Json;

        return context.Response.WriteAsJsonAsync(
            response.ProblemDetails,
            cancellationToken);
    }

    /// <summary>
    ///     Build the most adapted response from the given exception.
    /// </summary>
    /// <param name="ex"></param>
    /// <returns></returns>
    private static ProblemHttpResult BuildResponse(Exception ex)
        => ex switch
        {
            NotFoundException nfe => ProblemDetailsResultsExtension.NotFound(nfe.Message),
            ForbiddenException fe => ProblemDetailsResultsExtension.Forbidden(),
            ValidationException ve => ProblemDetailsResultsExtension.BadRequest(ve.Message),
            BadHttpRequestException bre => ProblemDetailsResultsExtension.BadGatewayResponse(bre.Message),
            _ => ProblemDetailsResultsExtension.ServerError(
                "Something unexpected prevent the application to handle your request.")
        };
}
