using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Domain.Events.Abstractions;

namespace WildGrowth.Domain.Events;

/// <summary>
///     Event triggered when a <see cref="User"/> being created.
/// </summary>
public class UserCreatedEvent : DomainEvent
{
    /// <summary>
    ///     Identifier of the user.
    /// </summary>
    public required Guid UserId { get; init; }

    /// <summary>
    ///     Pseudo of the user.
    /// </summary>
    /// <remarks>This is the pseudo retrieved in the Discord token.</remarks>
    public required string Pseudo { get; init; }
}
