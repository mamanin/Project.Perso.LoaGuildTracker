using WildGrowth.Api.Configuration;
using WildGrowth.Application.Models.Requests.Abstractions;

namespace WildGrowth.Api.Endpoints.Handlers;

/// <summary>
///     Handler to inject the oid in the request.
/// </summary>
public class OidInjectorHandler : IEndpointFilter
{
    /// <summary>
    ///     Inject the oid in the request.
    /// </summary>
    /// <param name="context"></param>
    /// <param name="next"></param>
    /// <returns></returns>
    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next)
    {
        var userId = context.HttpContext.User.GetUserId();

        if (context.Arguments.SingleOrDefault(x => x is InjectableUserIdRequest) is not InjectableUserIdRequest query)
            return Results.Problem(
                $"The query must implement {nameof(InjectableUserIdRequest)} to be able to inject the oid.",
                statusCode: StatusCodes.Status500InternalServerError);

        if (query.UserId is not null)
            return Results.Problem(statusCode: StatusCodes.Status418ImATeapot);

        query.UserId = userId;

        return await next(context);
    }
}

/// <summary>
///     Extensions for the <see cref="RouteHandlerBuilder" /> to inject the oid in the request.
/// </summary>
public static class OidInjectorHandlerRouteHandlerBuilderExtensions
{
    /// <summary>
    ///     Inject the oid in the request.
    /// </summary>
    /// <param name="builder"></param>
    /// <returns></returns>
    public static RouteHandlerBuilder InjectOid(this RouteHandlerBuilder builder)
    {
        builder.AddEndpointFilter<OidInjectorHandler>();
        builder.ProducesValidationProblem();
        return builder;
    }
}
