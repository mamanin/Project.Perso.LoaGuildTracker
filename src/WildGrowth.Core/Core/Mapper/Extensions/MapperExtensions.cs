namespace WildGrowth.Core.Mapper.Extensions;

/// <summary>
///     Extensions for <see cref="IMapperProvider"/>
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

    /// <summary>
    ///     Project the given queryable data source to the given type.
    /// </summary>
    /// <param name="source"></param>
    /// <param name="mapperProvider"></param>
    /// <typeparam name="TOut"></typeparam>
    /// <returns></returns>
    /// <exception cref="InvalidOperationException"></exception>
    public static IQueryable<TOut> ProjectTo<TOut>(this IQueryable<object> source, IMapperProvider mapperProvider)
    {
        var method = mapperProvider
            .RetrieveMapperMethod<TOut>(source.ElementType);

        return source
            .Select(x => (TOut)method.Invoke(null,
                new[]
                {
                    x
                })!);
    }
}
