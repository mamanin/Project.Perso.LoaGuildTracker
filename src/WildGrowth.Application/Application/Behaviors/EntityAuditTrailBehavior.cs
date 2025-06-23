using WildGrowth.Application.Commands.Abstractions;
using WildGrowth.Core.Mediator.Behaviors.Abstractions;
using WildGrowth.Domain.Entities.Tables;
using WildGrowth.Repositories.Tables;

namespace WildGrowth.Application.Behaviors;

/// <summary>
///     Entity audit trail behavior for commands.
/// </summary>
/// <typeparam name="TCommand"></typeparam>
/// <typeparam name="TResult"></typeparam>
public class EntityAuditTrailBehavior<TCommand, TResult> : PipelineBehavior<TCommand, TResult>
    where TCommand : IEntityAuditTrailCommand<TResult>
{
    private readonly IEntityAuditTrailRepository _entityAuditTrailRepository;

    public EntityAuditTrailBehavior(IEntityAuditTrailRepository entityAuditTrailRepository)
    {
        _entityAuditTrailRepository = entityAuditTrailRepository;
    }

    /// <inheritdoc />
    protected override ValueTask AfterAsync(TCommand request, TResult result, CancellationToken cancellationToken = default)
    {
        _entityAuditTrailRepository.Upsert(
            EntityAuditTrail.Create(request.EntityType, request.EntityId, DateTimeOffset.Now)
        );

        return ValueTask.CompletedTask;
    }
}
