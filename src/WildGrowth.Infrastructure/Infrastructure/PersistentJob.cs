using Microsoft.Extensions.Logging;
using Quartz;
using WildGrowth.Domain.Entities.Tables;
using WildGrowth.Extensions;
using WildGrowth.Repositories.Tables;

namespace WildGrowth.Infrastructure;

/// <summary>
///     Base class for persistent jobs that ensures only one instance of the job is running at any given time.
/// </summary>
/// <remarks>
///     <para>
///     This abstract class provides a foundation for implementing background jobs that require execution locking
///     to prevent multiple instances from running simultaneously. It uses Azure Table Storage through the
///     <see cref="IJobExecutionLockRepository"/> to manage distributed locking across multiple application instances.
///     </para>
///     <para>
///     The locking mechanism works by creating a unique lock <see cref="JobExecutionLock"/> entity in Azure Table Storage
///     based on the job name and a formatted fire time. If a lock cannot be acquired, the job execution is skipped,
///     ensuring that only one instance of the job runs at any given time period.
///     </para>
/// </remarks>
public abstract class PersistentJob : IJob
{
    private readonly ILogger<PersistentJob> _logger;
    private readonly IJobExecutionLockRepository _jobExecutionLockRepository;

    /// <summary>
    ///     Name of the job.
    /// </summary>
    protected abstract string JobName { get; }

    /// <summary>
    ///     The date format string used to create a unique lock key for job execution.
    /// </summary>
    /// <remarks>
    ///     <para>
    ///     This format is applied to the job's <see cref="IJobExecutionContext.FireTimeUtc"/> to generate the 
    ///     <see cref="JobExecutionLock.FormattedFireTimeUtc"/> property, which serves as the RowKey in Azure Table Storage
    ///     to prevent multiple instances of the same job from running simultaneously.
    ///     </para>
    ///     <para>
    ///     The format should be chosen based on your job's cron schedule to ensure proper locking granularity:
    ///     <list type="bullet">
    ///         <item><description>Make it precise enough to avoid unintended blocking of legitimate executions</description></item>
    ///         <item><description>Make it broad enough to prevent race conditions between multiple instances</description></item>
    ///         <item><description>Consider the frequency of your job when choosing the precision level</description></item>
    ///     </list>
    ///     </para>
    /// </remarks>
    /// <example>
    ///     <para>
    ///     Uses standard .NET DateTime format strings.
    ///     <list type="table">
    ///         <listheader>
    ///             <term>Job Frequency</term>
    ///             <description>Recommended Format</description>
    ///         </listheader>
    ///         <item>
    ///             <term>Daily (e.g., <c>0 0 12 * * ?</c>)</term>
    ///             <description>"yyyy-MM-dd" - Locks for the entire day</description>
    ///         </item>
    ///         <item>
    ///             <term>Weekly (e.g., <c>0 0 12 ? * SUN</c>)</term>
    ///             <description>"yyyy-'W'ww" - Locks for the entire week</description>
    ///         </item>
    ///         <item>
    ///             <term>Monthly (e.g., <c>0 0 12 1 * ?</c>)</term>
    ///             <description>"yyyy-MM" - Locks for the entire month</description>
    ///         </item>
    ///         <item>
    ///             <term>Hourly (e.g., <c>0 0 * * * ?</c>)</term>
    ///             <description>"yyyy-MM-dd-HH" - Locks for each hour</description>
    ///         </item>
    ///         <item>
    ///             <term>Every 15 minutes (e.g., <c>0 0/15 * * * ?</c>)</term>
    ///             <description>"yyyy-MM-dd-HH-mm" - Locks for each minute</description>
    ///         </item>
    ///     </list>
    ///     </para>
    /// </example>
    /// <seealso cref="JobExecutionLock.Create"/>
    /// <seealso cref="JobExecutionLock.FormattedFireTimeUtc"/>
    protected abstract string PersistentDateFormat { get; }

    protected PersistentJob(
        ILogger<PersistentJob> logger,
        IJobExecutionLockRepository jobExecutionLockRepository)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _jobExecutionLockRepository = jobExecutionLockRepository ?? throw new ArgumentNullException(nameof(jobExecutionLockRepository));
    }

    /// <summary>
    ///     Method that contains the actual job logic to be implemented by derived classes.
    /// </summary>
    /// <param name="context"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    protected abstract Task ProcessAsync(IJobExecutionContext context, CancellationToken cancellationToken = default);

    /// <inheritdoc />
    public async Task Execute(IJobExecutionContext context)
    {
        var execution = JobExecutionLock.Create(JobName, context.FireTimeUtc, PersistentDateFormat, context.FireInstanceId);

        var acquired = await _jobExecutionLockRepository.TryCreateAsync(
            execution,
            context.CancellationToken
        );

        if (!acquired)
            return;

        try
        {
            _logger.InfoJobStarting(DateTime.Now, JobName);

            await ProcessAsync(context, context.CancellationToken);

            _logger.InfoJobEnded(DateTime.Now, JobName);

            await _jobExecutionLockRepository.UpdateAsync(
                execution.Complete(),
                context.CancellationToken
            );
        }
        catch (Exception ex)
        {
            _logger.ErrorJobFailed(DateTime.Now, JobName, ex.Message);

            await _jobExecutionLockRepository.UpdateAsync(
                execution.Fail(ex.Message),
                context.CancellationToken
            );

            throw;
        }
    }
}
