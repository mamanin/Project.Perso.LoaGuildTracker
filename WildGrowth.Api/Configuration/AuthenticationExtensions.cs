using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Identity.Web;
using WildGrowth.Infrastructure.Options;

namespace WildGrowth.Api.Configuration;

/// <summary>
///     Authentication extensions.
/// </summary>
public static class AuthenticationExtensions
{
    /// <summary>
    ///     Object identifier claim type.
    /// </summary>
    private const string OidClaimType = "/objectidentifier";
    
    /// <summary>
    ///     Get the user id from the <see cref="ClaimsPrincipal"/>.
    /// </summary>
    /// <param name="claimsPrincipal"></param>
    /// <returns></returns>
    /// <exception cref="InvalidOperationException"></exception>
    public static Guid GetUserId(this ClaimsPrincipal claimsPrincipal)
    {
        var oidClaim = claimsPrincipal.Claims
            .FirstOrDefault(x => x.Type.Contains(OidClaimType))
            ?.Value;;

        if (string.IsNullOrEmpty(oidClaim) || Guid.TryParse(oidClaim, out var userId) is false)
            throw new InvalidOperationException("The endpoint requires authorization to be able to retreive the oid.");

        return userId;
    }
    
    /// <summary>
    ///     Add authentication using JWT Bearer token and Microsoft Identity Web API.
    /// </summary>
    /// <param name="services"></param>
    /// <param name="configuration"></param>
    /// <returns></returns>
    public static IServiceCollection AddAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddMicrosoftIdentityWebApi(configuration.GetSection(Adb2cOptions.OptionsKey));

        services.AddAuthorization();

        return services;
    }
}
