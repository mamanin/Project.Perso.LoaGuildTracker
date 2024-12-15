namespace WildGrowth.Application.Mappers;

/// <summary>
///     Extensions for <see cref="Mappers"/>.
/// </summary>
public static class MapperExtensions
{
    /// <summary>
    ///     Map the given item to the specified type.
    /// </summary>
    /// <param name="item"></param>
    /// <param name="additionalProperties"></param>
    /// <typeparam name="TOut"></typeparam>
    /// <returns></returns>
    /// <exception cref="InvalidOperationException"></exception>
    public static TOut MapTo<TOut>(this object item, object[]? additionalProperties = null)
    {
        if (item is null)
            throw new InvalidOperationException("The item to map cannot be null.");

        additionalProperties ??= [];

        var methods = item
            .GetType()
            .RetrieveMapperMethods<TOut>();

        return methods.Count switch
        {
            1 => (TOut)methods[0]
                .Invoke(null,
                    new[]
                        {
                            item
                        }
                        .Concat(additionalProperties)
                        .ToArray())!,
            0 => throw new InvalidOperationException($"No mapper found, for the mapping from {item.GetType().Name} to {typeof(TOut).Name}."),
            _ => throw new InvalidOperationException($"Multiple mappers found, for the mapping from {item.GetType().Name} to {typeof(TOut).Name}.")
        };
    }
}
