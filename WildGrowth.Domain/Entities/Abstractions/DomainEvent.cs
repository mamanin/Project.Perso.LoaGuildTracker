using MediatR;

namespace WildGrowth.Domain.Entities.Abstractions;

/// <summary>
///     Interface for domain events.
/// </summary>
public interface IDomainEvent : INotification;

/// <summary>
///     Abstract class for domain events.
/// </summary>
public abstract class DomainEvent : IDomainEvent
{
    /// <summary>
    ///     Date when the event occurred.
    /// </summary>
    public DateTimeOffset DateOccurred { get; protected init; } = DateTimeOffset.UtcNow;
}
