using WildGrowth.Providers;

namespace WildGrowth.Extensions;

/// <summary>
///     Extensions for mappers.
/// </summary>
public static class MapperExtensions
{
    /// <summary>
    ///     Map the given item to the specified type.
    /// </summary>
    /// <param name="item"></param>
    /// <param name="mapperProvider"></param>
    /// <typeparam name="TOut"></typeparam>
    /// <returns></returns>
    /// <exception cref="InvalidOperationException"></exception>
    public static TOut MapTo<TOut>(this object item, IMapperProvider mapperProvider)
    {
        var method = mapperProvider
            .RetrieveMapperMethod<TOut>(item.GetType());

        return (TOut)method.Invoke(null, [item])!;
    }
}
