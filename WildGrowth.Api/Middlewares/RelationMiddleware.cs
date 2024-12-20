using WildGrowth.Api.Utils;
using WildGrowth.Application.Providers;

namespace WildGrowth.Api.Middlewares;

/// <summary>
///     Middleware to format the response based on the status code
/// </summary>
public class RelationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IRelationRepositoryProvider _relationRepositoryProvider;

    public RelationMiddleware(RequestDelegate next, IRelationRepositoryProvider iRelationRepository)
    {
        _next = next;
        _relationRepositoryProvider = iRelationRepository;
    }

    /// <summary>
    ///     Invoke the middleware
    /// </summary>
    /// <param name="context"></param>
    public async Task InvokeAsync(HttpContext context)
    {
        var pathValue = context.Request.Path.Value;
        
        var relationItems = pathValue.ParsePathToDictionary();
        
        foreach (var (value, index) in relationItems.Select((value, i) => (value, i)))
        {
            var hasRelation = await _relationRepositoryProvider
                .GetRequiredRelationRepository(value.Key)
                .HasRelationAsync(
                    index == 0
                        ? context.User.GetUserId()
                        : relationItems.ElementAt(index - 1).Value,
                    value.Value);

            if (hasRelation)
                continue;

            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return;
        }

        await _next.Invoke(context);
    }
}

/// <summary>
///     Extension methods for <see cref="RelationMiddleware" />
/// </summary>
public static class RelationMiddlewareExtensions
{
    /// <summary>
    ///     Use the <see cref="RelationMiddleware" />
    /// </summary>
    /// <param name="app"></param>
    /// <returns></returns>
    public static IApplicationBuilder UseRelationAuthorization(this IApplicationBuilder app)
    {
        ArgumentNullException.ThrowIfNull(app);

        using var scope = app.ApplicationServices.CreateScope();
        var provider = scope.ServiceProvider.GetRequiredService<IRelationRepositoryProvider>();

        return app.UseMiddleware<RelationMiddleware>(provider);
    }
}
