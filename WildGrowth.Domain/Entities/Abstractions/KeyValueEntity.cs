namespace WildGrowth.Domain.Entities.Abstractions;

/// <summary>
///     Represents a key value entity.
/// </summary>
/// <typeparam name="K"></typeparam>
/// <typeparam name="V"></typeparam>
public class KeyValueEntity<K, V> where K : Enum where V : class
{
    /// <summary>
    ///     Key of the entity.
    /// </summary>
    public required K Key { get; init; }
    
    /// <summary>
    ///     Value of the entity.
    /// </summary>
    public required ICollection<V> Values { get; init; }
}