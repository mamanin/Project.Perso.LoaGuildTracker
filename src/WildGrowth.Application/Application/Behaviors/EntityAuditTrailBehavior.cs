using WildGrowth.Application.Commands.Abstractions;
using WildGrowth.Core.Mediator.Behaviors.Abstractions;

namespace WildGrowth.Application.Behaviors;

/// <summary>
///     Entity audit trail behavior for commands.
/// </summary>
/// <typeparam name="TCommand"></typeparam>
/// <typeparam name="TResult"></typeparam>
public class EntityAuditTrailBehavior<TCommand, TResult> : PipelineBehavior<TCommand, TResult>
    where TCommand : IEntityAuditTrailCommand<TResult>
{
}
