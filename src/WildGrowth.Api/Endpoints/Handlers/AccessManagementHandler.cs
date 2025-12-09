using WildGrowth.AccessManagement.Configurations;
using WildGrowth.AccessManagement.Models;
using WildGrowth.AccessManagement.Services;
using WildGrowth.Application.Models.Exceptions;
using WildGrowth.Utils;

namespace WildGrowth.Endpoints.Handlers;

/// <summary>
///     Validation filter checking if the user has the required permissions.
/// </summary>
public class AccessManagementHandler : IEndpointFilter
{
    private readonly ActionType? _actionType;
    private readonly IAuthenticationService _authenticationService;
    private readonly IEnumerable<string> _permission;

    /// <summary>
    ///     Obtain an instance of <see cref="AccessManagementHandler"/>.
    /// </summary>
    /// <param name="authenticationService"></param>
    /// <param name="actionType"></param>
    /// <param name="permission"></param>
    public AccessManagementHandler(
        IAuthenticationService authenticationService,
        ActionType? actionType,
        params string[] permission)
    {
        _authenticationService = authenticationService ?? throw new ArgumentNullException(nameof(authenticationService));
        _actionType = actionType;
        _permission = permission;
    }

    /// <inheritdoc />
    /// <exception cref="ArgumentNullException"></exception>
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var actionType = _actionType ?? ActionTypeConfiguration.GetKeyByMethod(context.HttpContext.Request.Method);

        if (!actionType.HasValue || !ActionTypeConfiguration.ActionContainsMethod(actionType.Value, context.HttpContext.Request.Method))
            throw new ArgumentException(nameof(ActionType));

        var subClaim = context.HttpContext.User.GetClaim(ClaimsPrincipalUtil.SubClaimType);

        if (string.IsNullOrWhiteSpace(subClaim) || !Guid.TryParse(subClaim, out var userId))
            throw new InvalidOperationException("The endpoint requires authorization to be able to retrieve the user id.");

        var hasAccess = await _authenticationService.HasAccessAsync(
            userId,
            context.HttpContext.Request.Path.Value,
            _permission,
            actionType.Value,
            context.HttpContext.RequestAborted
        );

        if (!hasAccess)
            throw new ForbiddenException();

        return await next(context);
    }
}

/// <summary>
///     Extension methods for <see cref="RouteHandlerBuilder"/> to add access management handler.
/// </summary>
public static class AccessManagementHandlerRouteHandlerBuilderExtensions
{
    /// <param name="builder"></param>
    extension(RouteHandlerBuilder builder)
    {
        /// <summary>
        ///     Check if the user has the required permissions on the request.
        /// </summary>
        /// <param name="permission"></param>
        /// <returns></returns>
        public RouteHandlerBuilder Authorize(params string[] permission)
            => Authorize(builder, null, permission);

        /// <summary>
        ///     Check if the user has the required permissions for the given action type.
        /// </summary>
        /// <param name="actionType"></param>
        /// <param name="permission"></param>
        /// <returns></returns>
        public RouteHandlerBuilder Authorize(ActionType? actionType, params string[] permission)
        {
            builder.AddEndpointFilter(async (context, next) =>
            {
                var authenticationService = context.HttpContext.RequestServices.GetRequiredService<IAuthenticationService>();

                return await new AccessManagementHandler(authenticationService, actionType, permission).InvokeAsync(context, next);
            });

            return builder;
        }
    }
}
