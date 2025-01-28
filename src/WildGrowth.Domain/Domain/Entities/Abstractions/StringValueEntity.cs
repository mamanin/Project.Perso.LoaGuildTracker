namespace WildGrowth.Domain.Domain.Entities.Abstractions;

/// <summary>
///     Represents a key value entity.
/// </summary>
/// <typeparam name="TValue"></typeparam>
public record StringValueEntity<TValue>
    where TValue : class
{
    /// <summary>
    ///     Key of the entity.
    /// </summary>
    public required string Key { get; init; }

    /// <summary>
    ///     Value of the entity.
    /// </summary>
    public required TValue Value { get; init; }
}
