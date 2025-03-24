using System.Reflection;
using WildGrowth.Application.Mappers;

namespace WildGrowth.Application;

/// <inheritdoc />
public class MapperProvider : IMapperProvider
{
    private readonly IReadOnlyList<MethodInfo> _methodInfos;

    public MapperProvider()
    {
        var mappers = typeof(ApplicationTargetAssembly)
            .Assembly
            .GetTypes()
            .Where(t =>
                t.GetCustomAttributes<ProjectableAttribute>(false).Any())
            .ToList();
        
        _methodInfos = mappers
            .SelectMany(mapperType =>
                mapperType
                    .GetMethods()
                    .Where(m => 
                        m.GetParameters().Length == 1
                        && m.ReturnType != typeof(void)
                        && m.ReturnType != typeof(Task<>)))
            .ToList();
    }
    
    /// <inheritdoc />
    public MethodInfo RetrieveMapperMethod<TOut>(Type tIn)
    {
        var methods =  _methodInfos
            .Where(m =>
                m.GetParameters()[0].ParameterType == tIn
                && m.ReturnType == typeof(TOut))
            .ToList();
        
        return methods.Count switch
        {
            1 => methods.First(),
            0 => throw new InvalidOperationException(
                $"No mapper found, for the mapping from {tIn.Name} to {typeof(TOut).Name}."),
            _ => throw new InvalidOperationException(
                $"Multiple mappers found, for the mapping from {tIn.Name} to {typeof(TOut).Name}.")
        };
    }
}
