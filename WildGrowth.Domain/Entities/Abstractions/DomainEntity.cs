using System.Collections;
using WildGrowth.Domain.Entities.Events;

namespace WildGrowth.Domain.Entities.Abstractions;

public class DomainEntity
{
    public DomainEventCollection DomainEvents { get; } = [];
}

public class DomainEventCollection : IReadOnlyCollection<IDomainEvent>
{
    private readonly List<IDomainEvent> _domainEvents = [];

    public int Count => _domainEvents.Count;

    public IEnumerator<IDomainEvent> GetEnumerator() 
        => _domainEvents.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() 
        => _domainEvents.GetEnumerator();

    public void Add(IDomainEvent eventItem) 
        => _domainEvents.Add(eventItem);

    public void Remove(IDomainEvent eventItem) 
        => _domainEvents.Remove(eventItem);

    public void Clear() 
        => _domainEvents.Clear();
}