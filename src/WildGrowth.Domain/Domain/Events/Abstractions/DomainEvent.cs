using WildGrowth.Core.Mediator;
using WildGrowth.Core.Mediator.Abstractions;

namespace WildGrowth.Domain.Events.Abstractions;

/// <summary>
///     Interface for <see cref="DomainEvent" />.
/// </summary>
public interface IDomainEvent : INotification;

/// <summary>
///     Abstract class for <see cref="DomainEvent" />.
/// </summary>
public abstract class DomainEvent : IDomainEvent
{
    /// <summary>
    ///     Date when the event occurred.
    /// </summary>
    public DateTimeOffset DateOccurred { get; protected init; } = DateTimeOffset.UtcNow;
}
