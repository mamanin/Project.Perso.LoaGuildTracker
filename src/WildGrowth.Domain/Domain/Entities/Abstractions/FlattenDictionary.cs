using System.Collections;

namespace WildGrowth.Domain.Entities.Abstractions;

/// <summary>
///     Flatten dictionary entity.
/// </summary>
/// <remarks>
///     Ef core does not support <see cref="Dictionary{TKey,TValue}"/> so we must use a custom dictionary flattened.
/// </remarks>
/// <typeparam name="TKey"></typeparam>
/// <typeparam name="TValue"></typeparam>
public record FlattenDictionary<TKey, TValue> : ICollection<FlattenKeyValuePair<TKey, TValue>>
    where TValue : class
{
    /// <summary>
    ///     List of items in the dictionary.
    /// </summary>
    private readonly List<FlattenKeyValuePair<TKey, TValue>> _items = [];

    /// <inheritdoc />
    public int Count => _items.Count;

    /// <inheritdoc />
    public bool IsReadOnly { get; }

    /// <summary>
    ///     Default constructor.
    /// </summary>
    public FlattenDictionary()
    {
        IsReadOnly = false;
    }

    /// <summary>
    ///     Constructor with read-only option.
    /// </summary>
    /// <param name="isReadOnly"></param>
    public FlattenDictionary(bool isReadOnly)
    {
        IsReadOnly = isReadOnly;
    }

    /// <summary>
    ///     Constructor with items and read-only option.
    /// </summary>
    /// <param name="items"></param>
    /// <param name="isReadOnly"></param>
    public FlattenDictionary(IEnumerable<FlattenKeyValuePair<TKey, TValue>> items, bool isReadOnly = false)
    {
        _items.AddRange(items);
        IsReadOnly = isReadOnly;
    }

    /// <inheritdoc />
    public IEnumerator<FlattenKeyValuePair<TKey, TValue>> GetEnumerator()
        => _items.GetEnumerator();

    /// <inheritdoc />
    IEnumerator IEnumerable.GetEnumerator()
        => GetEnumerator();

    /// <inheritdoc />
    public void Add(FlattenKeyValuePair<TKey, TValue> item)
    {
        if (IsReadOnly)
            throw new NotSupportedException("Collection is read-only");

        _items.Add(item);
    }

    /// <inheritdoc />
    public void Clear()
    {
        if (IsReadOnly)
            throw new NotSupportedException("Collection is read-only");

        _items.Clear();
    }

    /// <inheritdoc />
    public bool Contains(FlattenKeyValuePair<TKey, TValue> item)
        => _items.Contains(item);

    /// <inheritdoc />
    public void CopyTo(FlattenKeyValuePair<TKey, TValue>[] array, int arrayIndex)
    {
        ArgumentNullException.ThrowIfNull(array);
        ArgumentOutOfRangeException.ThrowIfNegative(arrayIndex);

        if (array.Length - arrayIndex < Count)
            throw new ArgumentException("Not enough elements after arrayIndex in the destination array.");

        _items.CopyTo(array, arrayIndex);
    }

    /// <inheritdoc />
    public bool Remove(FlattenKeyValuePair<TKey, TValue> item)
        => IsReadOnly ? throw new NotSupportedException("Collection is read-only") : _items.Remove(item);
}

/// <summary>
///     Flatten key value pair entity.
/// </summary>
/// <typeparam name="TKey"></typeparam>
/// <typeparam name="TValue"></typeparam>
public record FlattenKeyValuePair<TKey, TValue>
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
