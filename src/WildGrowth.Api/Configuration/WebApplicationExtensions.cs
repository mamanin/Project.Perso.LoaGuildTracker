using WildGrowth.Middlewares;
using WildGrowth.Options;

namespace WildGrowth.Configuration;

/// <summary>
///     Web application extensions for application purpose.
/// </summary>
public static class WebApplicationExtensions
{
    /// <summary>
    ///     Configure the application middlewares.
    /// </summary>
    /// <param name="app">Web application.</param>
    /// <returns></returns>
    public static WebApplication ConfigureMiddlewares(this WebApplication app)
    {
        // Use the CORS middleware.
        app.UseCors(ApplicationOptions.AllowCorsClientApp);
        
        // Use the result middlewares.
        app.UseHttpsRedirection();
        app.UseExceptionHandler();
        app.UseResponseFormatting();

        // Use the authentication and authorization middlewares.
        app.UseAuthentication();
        app.UseRouting();
        app.UseAuthorization();

        // Use the health checks middlewares.
        app.UseHealthChecks();

        return app;
    }
}
