using Azure.Data.Tables;
using WildGrowth.Core.TableSet.Abstractions;
using WildGrowth.Core.TableSet.Extensions;
using WildGrowth.Core.TableSet.Models.Types;
using WildGrowth.Domain.Entities.Tables;
using WildGrowth.Persistence;

namespace WildGrowth.Repositories.Tables;

/// <summary>
///     Repository for the <see cref="EntityAuditTrail"/> entity.
/// </summary>
public class EntityAuditTrailRepository : IEntityAuditTrailRepository
{
    private readonly ITableSet<EntityAuditTrail> _entityAuditTrails;

    public EntityAuditTrailRepository(ITableContext context)
    {
        _entityAuditTrails = context.EntityAuditTrails ?? throw new ArgumentNullException(nameof(context));
    }

    /// <inheritdoc />
    public async Task<IEnumerable<EntityAuditTrail>> ListSinceAsync(string entityType, DateTimeOffset dateTime, CancellationToken cancellationToken = default)
        => await _entityAuditTrails
            .AsQueryable()
            .Where(nameof(EntityAuditTrail.PartitionKey), entityType)
            .Where(nameof(EntityAuditTrail.LastUpdated),
                dateTime.ToUnixTimeSeconds().ToString(),
                type: typeof(long),
                comparisonType: QueryFilterComparisonsType.GreaterThanOrEqual)
            .ToListAsync(cancellationToken);

    /// <inheritdoc />
    public void Upsert(EntityAuditTrail entityAuditTrail)
        => _entityAuditTrails.Upsert(entityAuditTrail);

    /// <inheritdoc />
    public void RemoveMany(IEnumerable<EntityAuditTrail> entityAuditTrails)
        => _entityAuditTrails.RegisterActions(TableTransactionActionType.Delete, entityAuditTrails);
}
