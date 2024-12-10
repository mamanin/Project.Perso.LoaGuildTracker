namespace WildGrowth.Domain.Entities.Abstractions;

/// <summary>
///     Represents a key value entity.
/// </summary>
/// <typeparam name="TKey"></typeparam>
/// <typeparam name="TValue"></typeparam>
public record KeyValueEntity<TKey, TValue> 
    where TKey : Enum 
    where TValue : class
{
    /// <summary>
    ///     Key of the entity.
    /// </summary>
    public required TKey Key { get; init; }
    
    /// <summary>
    ///     Value of the entity.
    /// </summary>
    public required TValue Value { get; init; }
}