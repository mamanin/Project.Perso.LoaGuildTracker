using System.Collections.Frozen;
using System.Reflection;
using WildGrowth.Core.Mapper.Attributes;
using WildGrowth.Core.Mapper.Configurations;

namespace WildGrowth.Core.Mapper;

/// <summary>
///     Provider for mappers.
/// </summary>
/// <remarks>The mappers must have the attribute <see cref="DiscoveryConfiguration"/> to be registered.</remarks>
public interface IMapperProvider
{
    /// <summary>
    ///     Retrieve the method that can be used to map from <paramref name="tIn"/> to <typeparamref name="TOut"/>.
    /// </summary>
    /// <param name="tIn"></param>
    /// <typeparam name="TOut"></typeparam>
    /// <returns></returns>
    MethodInfo RetrieveMapperMethod<TOut>(Type tIn);
}

/// <inheritdoc />
public class MapperProvider : IMapperProvider
{
    private readonly FrozenDictionary<(Type tIn, Type tOut), MethodInfo> _mappers;

    public MapperProvider(DiscoveryConfiguration discoveryConfiguration)
    {
        _mappers = discoveryConfiguration
            .Assemblies
            .SelectMany(assembly =>
                assembly
                    .GetTypes()
                    .Where(t =>
                        t.GetCustomAttributes<ProjectableAttribute>(false).Any())
                    .SelectMany(mapperType =>
                        mapperType
                            .GetMethods()
                            .Where(m =>
                                m.GetParameters().Length is 1
                                && m.ReturnType != typeof(void)
                                && m is { IsStatic: true, IsPublic: true }
                            )
                    )
            )
            .ToFrozenDictionary(
                x => (x.GetParameters()[0].ParameterType, x.ReturnType),
                x => x
            );
    }

    /// <inheritdoc />
    public MethodInfo RetrieveMapperMethod<TOut>(Type tIn)
        => _mappers.TryGetValue((tIn, typeof(TOut)), out var mapper)
            ? mapper
            : throw new InvalidOperationException($"No mapper found, for the mapping from {tIn.Name} to {typeof(TOut).Name}.");
}
