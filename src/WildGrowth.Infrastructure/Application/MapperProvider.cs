using System.Collections.Frozen;
using System.Reflection;
using WildGrowth.Application.Mappers;
using WildGrowth.Providers;

namespace WildGrowth.Application;

/// <inheritdoc />
public class MapperProvider : IMapperProvider
{
    private readonly FrozenDictionary<(Type tIn, Type tOut), MethodInfo> _mappers;

    public MapperProvider()
    {
        _mappers = typeof(ApplicationTargetAssembly)
            .Assembly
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
