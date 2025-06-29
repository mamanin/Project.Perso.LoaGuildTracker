using WildGrowth.Application.Models.Requests.Abstractions;
using WildGrowth.Utils;

namespace WildGrowth.Endpoints.Handlers;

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
        var subClaim = context.HttpContext.User.GetClaim(ClaimsPrincipalUtil.SubClaimType);

        if (context.Arguments.SingleOrDefault(x => x is InjectableUserIdRequest) is not InjectableUserIdRequest query)
            throw new ArgumentException(nameof(InjectableUserIdRequest));

        query.SubClaim = subClaim;

        if (query.RetrievePseudo)
            query.NameClaim = context.HttpContext.User.GetClaim(ClaimsPrincipalUtil.NameClaimType);

        return await next(context);
    }
}

/// <summary>
///     Extensions for the <see cref="RouteHandlerBuilder"/> to inject the oid in the request.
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
