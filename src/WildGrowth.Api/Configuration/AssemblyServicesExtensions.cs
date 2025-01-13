using System.Reflection;

namespace WildGrowth.Api.Configuration;

/// <summary>
///     Assembly services extensions for application purpose.
/// </summary>
public static class AssemblyServicesExtensions
{
    /// <summary>
    ///     Add services from an assembly to the service collection to let the application running as intended.
    /// </summary>
    /// <param name="services"></param>
    /// <param name="assembly"></param>
    /// <param name="interfaceServiceType"></param>
    /// <returns></returns>
    public static IServiceCollection AddAssemblyServices(this IServiceCollection services, Assembly assembly, Type interfaceServiceType)
    {
        var servicesTypes = assembly
            .GetTypes()
            .Where(t =>
                interfaceServiceType.IsAssignableFrom(t)
                && t is { IsInterface: false, IsAbstract: false });

        foreach (var servicesType in servicesTypes)
        {
            services.AddScoped(
                interfaceServiceType,
                servicesType
            );
        }

        return services;
    }
}
