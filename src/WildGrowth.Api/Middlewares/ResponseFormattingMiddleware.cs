using WildGrowth.Extensions;

namespace WildGrowth.Middlewares;

/// <summary>
///     Middleware to format the response based on the status code
/// </summary>
public class ResponseFormattingMiddleware
{
    private readonly RequestDelegate _next;

    public ResponseFormattingMiddleware(RequestDelegate next)
    {
        _next = next ?? throw new ArgumentNullException(nameof(next));
    }

    /// <summary>
    ///     Invoke the middleware
    /// </summary>
    /// <param name="context"></param>
    public async Task InvokeAsync(HttpContext context)
    {
        await _next.Invoke(context);

        switch (context.Response.StatusCode)
        {
            case StatusCodes.Status403Forbidden:
                await context.Response.WriteAsJsonAsync(
                    ProblemDetailsResultsExtension.Forbidden()
                        .ProblemDetails
                );
                break;
            case StatusCodes.Status401Unauthorized:
                await context.Response.WriteAsJsonAsync(
                    ProblemDetailsResultsExtension.Unauthorized()
                        .ProblemDetails
                );
                break;
        }
    }
}

/// <summary>
///     Extension methods for <see cref="ResponseFormattingMiddleware" />
/// </summary>
public static class ResponseFormattingMiddlewareExtensions
{
    /// <summary>
    ///     Use the <see cref="ResponseFormattingMiddleware" />
    /// </summary>
    /// <param name="app"></param>
    /// <returns></returns>
    public static IApplicationBuilder UseResponseFormatting(this IApplicationBuilder app)
        => app.UseMiddleware<ResponseFormattingMiddleware>();
}
