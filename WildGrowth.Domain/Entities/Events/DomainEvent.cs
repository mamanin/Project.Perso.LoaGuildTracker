using MediatR;

namespace WildGrowth.Domain.Entities.Events;

public interface IDomainEvent : INotification { }

public abstract class DomainEvent : IDomainEvent
{
    public bool IsPublished { get; set; }
    public DateTimeOffset DateOccurred { get; protected set; } = DateTimeOffset.UtcNow;
}