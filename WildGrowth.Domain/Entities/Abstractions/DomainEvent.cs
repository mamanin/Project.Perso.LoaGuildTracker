using MediatR;

namespace WildGrowth.Domain.Entities.Abstractions;

public interface IDomainEvent : INotification;

public abstract class DomainEvent : IDomainEvent
{
    public DateTimeOffset DateOccurred { get; protected set; } = DateTimeOffset.UtcNow;
}

public class TestDomainEvent : DomainEvent
{
    public int TestNumber { get; set; }
}