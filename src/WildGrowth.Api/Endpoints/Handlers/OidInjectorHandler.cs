using WildGrowth.Api.Extensions;
using WildGrowth.Api.Utils;
using WildGrowth.Application.Application.Models.Requests.Abstractions;

namespace WildGrowth.Api.Endpoints.Handlers;

/// <summary>
///     Handler to inject the oid in the request.
/// </summary>
public class OidInjectorHandler : IEndpointFilter
{
    /// <inheritdoc />
    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next)
    {
        var userId = context.HttpContext.User.GetUserId();

        if (context.Arguments.SingleOrDefault(x => x is InjectableObjectIdRequest) is not InjectableObjectIdRequest query)
            return ProblemDetailsResultsExtension.ServerError($"The query must implement {nameof(InjectableObjectIdRequest)} to be able to inject the oid.");

        query.ObjectId = userId;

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
    public static RouteHandlerBuilder InjectObjectId(this RouteHandlerBuilder builder)
    {
        builder.AddEndpointFilter<OidInjectorHandler>();
        return builder;
    }
}
