using System.Collections;
using System.Runtime.Serialization;
using Azure.Data.Tables;
using WildGrowth.Domain.Events.Abstractions;

namespace WildGrowth.Domain.Entities.Abstractions;

/// <summary>
///     Base class for entities using <see cref="DomainEvent" />.
/// </summary>
public record DomainEntity
{
    /// <summary>
    ///     Collection of <see cref="DomainEvent" />.
    ///     Ignore during serialization added for <see cref="ITableEntity" />.
    /// </summary>
    [IgnoreDataMember]
    public DomainEventCollection DomainEvents { get; } = [];
}

/// <summary>
///     Collection of <see cref="DomainEvent" />.
/// </summary>
public class DomainEventCollection : IReadOnlyCollection<IDomainEvent>
{
    /// <summary>
    ///     List of <see cref="DomainEvent" />.
    /// </summary>
    private readonly List<IDomainEvent> _domainEvents = [];

    /// <summary>
    ///     Gets the count of <see cref="DomainEvent" />.
    /// </summary>
    public int Count
    {
        get => _domainEvents.Count;
    }

    /// <summary>
    ///     Gets the enumerator.
    /// </summary>
    /// <returns></returns>
    public IEnumerator<IDomainEvent> GetEnumerator()
        => _domainEvents.GetEnumerator();

    /// <summary>
    ///     Gets the enumerator.
    /// </summary>
    /// <returns></returns>
    IEnumerator IEnumerable.GetEnumerator()
        => _domainEvents.GetEnumerator();

    /// <summary>
    ///     Adds a <see cref="DomainEvent" />.
    /// </summary>
    /// <param name="eventItem"></param>
    public void Add(IDomainEvent eventItem)
        => _domainEvents.Add(eventItem);

    /// <summary>
    ///     Removes a <see cref="DomainEvent" />.
    /// </summary>
    /// <param name="eventItem"></param>
    public void Remove(IDomainEvent eventItem)
        => _domainEvents.Remove(eventItem);

    /// <summary>
    ///     Clears the list of <see cref="DomainEvent" />.
    /// </summary>
    public void Clear()
        => _domainEvents.Clear();
}
