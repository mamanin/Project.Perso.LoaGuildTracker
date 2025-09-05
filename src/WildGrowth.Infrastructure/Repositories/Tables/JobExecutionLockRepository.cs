using Azure.Data.Tables;
using Microsoft.Extensions.Options;
using WildGrowth.Domain.Entities.Tables;
using WildGrowth.Options;
using WildGrowth.Repositories.Tables.Abstractions;

namespace WildGrowth.Repositories.Tables;

/// <summary>
///     Interface for the <see cref="JobExecutionLock"/> entity repository.
/// </summary>
public interface IJobExecutionLockRepository
{
    /// <summary>
    ///     Try to add a new <see cref="JobExecutionLock"/> to the table.
    ///     Returns false if an entity with the same PartitionKey and RowKey already exists.
    /// </summary>
    /// <param name="entity"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public Task<bool> TryCreateAsync(JobExecutionLock entity, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Update an existing <see cref="JobExecutionLock"/> in the table.
    /// </summary>
    /// <param name="entity"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public Task UpdateAsync(JobExecutionLock entity, CancellationToken cancellationToken = default);
}

/// <summary>
///     Repository for the <see cref="JobExecutionLock"/> entity.
/// </summary>
public class JobExecutionLockRepository : BaseTableClient, IJobExecutionLockRepository
{
    public JobExecutionLockRepository(
        TableServiceClient serviceClient,
        IOptions<TableStorageOptions> options)
        : base(serviceClient, options.Value.JobExecutionLocksTableName) { }

    /// <inheritdoc />
    public Task<bool> TryCreateAsync(JobExecutionLock entity, CancellationToken cancellationToken = default)
        => TryAddAsync(entity, cancellationToken);

    /// <inheritdoc />
    public Task UpdateAsync(JobExecutionLock entity, CancellationToken cancellationToken = default)
        => ReplaceAsync(entity, cancellationToken);
}
