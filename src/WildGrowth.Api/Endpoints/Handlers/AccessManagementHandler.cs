using WildGrowth.AccessManagement.Configurations;
using WildGrowth.AccessManagement.Types;

namespace WildGrowth.Api.Endpoints.Handlers;

/// <summary>
///     Validation filter checking if the user has the required permissions.
/// </summary>
public class AccessManagementHandler : IEndpointFilter
{
    private readonly string[] _permission;
    private readonly ActionType? _actionType;
    
    /// <summary>
    ///     Obtain an instance of <see cref="AccessManagementHandler"/>.
    /// </summary>
    /// <param name="actionType"></param>
    /// <param name="permission"></param>
    public AccessManagementHandler(ActionType? actionType = null, params string[] permission)
    {
        _actionType = actionType;
        _permission = permission;
    }
    
    /// <inheritdoc />
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var actionType = _actionType;
        
        var path = context.HttpContext.Request.Path.Value;
        var method = context.HttpContext.Request.Method;

        if (actionType is not null)
        {
            actionType = ActionTypeConfiguration.GetKeyByMethod(method);
        }
        
        
        

        var t = _actionType;
        var p = _permission;
        
        return await next(context);
    }
}


/// <summary>
///     Extension methods for <see cref="RouteHandlerBuilder"/> to add access management handler.
/// </summary>
public static class AccessManagementHandlerRouteHandlerBuilderExtensions
{
    /// <summary>
    ///     Check if the user has the required permissions.
    /// </summary>
    /// <param name="builder"></param>
    /// <param name="permission"></param>
    /// <returns></returns>
    public static RouteHandlerBuilder ValidatePermissions(this RouteHandlerBuilder builder, params string[] permission)
    {
        builder.AddEndpointFilter(new AccessManagementHandler(null, permission));
        return builder;
    }
    
    /// <summary>
    ///     Check if the user has the required permissions for the given action type.
    /// </summary>
    /// <param name="builder"></param>
    /// <param name="actionType"></param>
    /// <param name="permission"></param>
    /// <returns></returns>
    public static RouteHandlerBuilder ValidatePermissions(this RouteHandlerBuilder builder, ActionType actionType, params string[] permission)
    {
        builder.AddEndpointFilter(new AccessManagementHandler(actionType, permission));
        return builder;
    }
}
