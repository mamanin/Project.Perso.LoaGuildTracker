using MediatR;

namespace WildGrowth.Domain.Entities.Abstractions;

public interface IDomainEvent : INotification;

public abstract class DomainEvent : IDomainEvent
{
    public DateTimeOffset DateOccurred { get; protected init; } = DateTimeOffset.UtcNow;
}
