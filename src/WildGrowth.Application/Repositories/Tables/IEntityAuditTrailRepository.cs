using WildGrowth.Domain.Entities.Tables;

namespace WildGrowth.Repositories.Tables;

/// <summary>
///     Repository for an <see cref="EntityAuditTrail"/>.
/// </summary>
public interface IEntityAuditTrailRepository
{
    /// <summary>
    ///     Lists all <see cref="EntityAuditTrail"/> since a specified date and time asynchronously.
    /// </summary>
    /// <param name="entityType"></param>
    /// <param name="dateTime"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<IEnumerable<EntityAuditTrail>> ListSinceAsync(string entityType, DateTimeOffset dateTime, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Creates a new <see cref="EntityAuditTrail"/>.
    /// </summary>
    /// <param name="entityAuditTrail"></param>
    void Upsert(EntityAuditTrail entityAuditTrail);

    /// <summary>
    ///     Removes multiple <see cref="EntityAuditTrail"/>.
    /// </summary>
    /// <param name="entityAuditTrails"></param>
    void RemoveMany(IEnumerable<EntityAuditTrail> entityAuditTrails);
}
