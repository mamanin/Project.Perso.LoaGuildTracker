using System.Text.RegularExpressions;
using WildGrowth.Api.Configuration;
using WildGrowth.Application.Providers;
using WildGrowth.Application.Providers.Definitions;

namespace WildGrowth.Api.Middlewares;


/// <summary>
///     Middleware to format the response based on the status code
/// </summary>
public class AgentMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IAgentRelationProvider _agentRelationProvider;

    public AgentMiddleware(RequestDelegate next, IAgentRelationProvider agentRelation)
    {
        _next = next;
        _agentRelationProvider = agentRelation;
    }

    /// <summary>
    ///     Invoke the middleware
    /// </summary>
    /// <param name="context"></param>
    public async Task InvokeAsync(HttpContext context)
    {
        var pathValue = context.Request.Path.Value;
        
        if (pathValue is null)
        {
            await _next.Invoke(context);
            return;
        }
        
        var (type, endpointPath) = pathValue.GetRoutesPath();
        
        var match = Regex.Match(pathValue, @$"\{endpointPath}\/([0-9a-fA-F\-]{{36}})");
        
        if (!match.Success || !Guid.TryParse(match.Groups[1].Value, out var targetId))
        {
            await _next.Invoke(context);
            return;
        }
        
        var isAgent = await _agentRelationProvider
            .GetRequiredAgentRelationRepository(type)
            .IsAgentAsync(context.User.GetUserId(), targetId);
        
        if (!isAgent)
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return;
        }
        
        await _next.Invoke(context);
    }
}

/// <summary>
///     Extension methods for <see cref="AgentMiddleware"/>
/// </summary>
public static class AgentMiddlewareExtensions
{
    /// <summary>
    ///     Use the <see cref="AgentMiddleware"/>
    /// </summary>
    /// <param name="app"></param>
    /// <returns></returns>
    public static IApplicationBuilder UseAgentAuthorization(this IApplicationBuilder app)
    {
        ArgumentNullException.ThrowIfNull(app);

        using var scope = app.ApplicationServices.CreateScope();
        var provider = scope.ServiceProvider.GetRequiredService<IAgentRelationProvider>();
        
        return app.UseMiddleware<AgentMiddleware>(provider);
    }
}
