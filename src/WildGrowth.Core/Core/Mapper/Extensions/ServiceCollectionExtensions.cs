using Microsoft.Extensions.DependencyInjection;
using WildGrowth.Core.Mapper.Attributes;
using WildGrowth.Core.Mapper.Configurations;

namespace WildGrowth.Core.Mapper.Extensions;

/// <summary>
///     Extension methods for <see cref="IServiceCollection"/> the mapper provider.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    ///     Configures and adds the mapper provider to the <see cref="IServiceCollection"/>.
    /// </summary>
    /// <param name="services"></param>
    /// <param name="configure"></param>
    public static void AddMappers(this IServiceCollection services, Action<MapperConfiguration> configure)
    {
        var configuration = new MapperConfiguration();
        configure(configuration);

        services.AddSingleton(configuration.Discovery);
        services.AddSingleton<IMapperProvider, MapperProvider>();
    }
}
