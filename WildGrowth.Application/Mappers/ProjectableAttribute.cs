using System.Reflection;

namespace WildGrowth.Application.Mappers;

/// <summary>
///     Attribute allowing to identify mappers that can be used by assembly.
///     <see>
///         <cref>IQueryableExtensions.ProjectTo</cref>
///     </see>
///     <see>
///         <cref>MapperExtensions.MapTo</cref>
///     </see>
/// </summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public class ProjectableAttribute : Attribute;

/// <summary>
///     Extensions for <see cref="ProjectableAttribute"/>.
/// </summary>
public static class ProjectableAttributeExtension
{
    /// <summary>
    ///     Retrieve all the methods that can be used to map from <paramref name="tIn"/> to <typeparamref name="TOut"/>.
    /// </summary>
    /// <param name="tIn"></param>
    /// <typeparam name="TOut"></typeparam>
    /// <returns></returns>
    /// <exception cref="InvalidOperationException"></exception>
    public static List<MethodInfo> RetrieveMapperMethods<TOut>(this Type tIn)
    {
        var mapperTypes = typeof(ApplicationTargetAssembly)
            .Assembly
            .GetTypes()
            .Where(t =>
                t.GetCustomAttributes(typeof(ProjectableAttribute), false).Length != 0)
            .ToList();

        if (mapperTypes.Count == 0)
            throw new InvalidOperationException($"No mappers found with the attribute {nameof(ProjectableAttribute)}.");

        return mapperTypes
            .SelectMany(mapperType =>
                mapperType
                    .GetMethods()
                    .Where(m =>
                        m.GetParameters().Length == 1 &&
                        m.GetParameters()[0].ParameterType == tIn &&
                        m.ReturnType == typeof(TOut)))
            .ToList();
    }
}
