using Microsoft.Extensions.Logging;
using WildGrowth.Application.Commands.Abstractions;
using WildGrowth.Core.Mediator.Behaviors.Abstractions;
using WildGrowth.Domain.Entities.Tables;
using WildGrowth.Extensions;
using WildGrowth.Repositories.Tables;

namespace WildGrowth.Application.Behaviors;

/// <summary>
///     Behavior for handling entity audit trail commands.
/// </summary>
/// <typeparam name="TCommand"></typeparam>
/// <typeparam name="TResult"></typeparam>
public class EntityAuditTrailBehavior<TCommand, TResult> : PipelineBehavior<TCommand, TResult>
    where TCommand : IEntityAuditTrailCommand<TResult>
{
    private readonly ILogger<EntityAuditTrailBehavior<TCommand, TResult>> _logger;
    private readonly IEntityAuditTrailRepository _entityAuditTrailRepository;

    public EntityAuditTrailBehavior(ILogger<EntityAuditTrailBehavior<TCommand, TResult>> logger, IEntityAuditTrailRepository entityAuditTrailRepository)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _entityAuditTrailRepository = entityAuditTrailRepository ?? throw new ArgumentNullException(nameof(entityAuditTrailRepository));
    }

    /// <inheritdoc />
    protected override ValueTask AfterAsync(TCommand request, TResult result, CancellationToken cancellationToken = default)
    {
        _logger.InfoSavingEntityAuditTrail(DateTime.Now, request.EntityType, request.EntityId);

        _entityAuditTrailRepository.Upsert(
            EntityAuditTrail.Create(request.EntityType, request.EntityId, DateTimeOffset.Now)
        );

        return ValueTask.CompletedTask;
    }
}
