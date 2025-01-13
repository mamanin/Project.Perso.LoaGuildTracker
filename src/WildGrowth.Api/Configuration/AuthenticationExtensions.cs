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
