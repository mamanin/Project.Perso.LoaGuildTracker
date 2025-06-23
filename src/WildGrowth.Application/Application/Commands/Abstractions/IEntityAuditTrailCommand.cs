using WildGrowth.Application.Behaviors;
using WildGrowth.Core.Mediator;

namespace WildGrowth.Application.Commands.Abstractions;

/// <summary>
///     Command interface for heartbeat tracking.
/// </summary>
/// <typeparam name="TResult"></typeparam>
/// <remarks>
///     Entity audit trail commands are used to track the last update time of entities.
///     Behaved by the <see cref="EntityAuditTrailBehavior{TCommand,TResult}"/>.
/// </remarks>
public interface IEntityAuditTrailCommand<out TResult> : ICommand<TResult>
{
    /// <summary>
    ///     Entity type that this <see cref="ICommand{TResult}"/> is associated with.
    /// </summary>
    public abstract string EntityType { get; }

    /// <summary>
    ///     Entity id that this <see cref="ICommand{TResult}"/> is associated with.
    /// </summary>
    public abstract Guid EntityId { get; }
}
