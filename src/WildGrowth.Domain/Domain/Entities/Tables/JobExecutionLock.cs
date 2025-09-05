using WildGrowth.Domain.Entities.Tables.Abstractions;

namespace WildGrowth.Domain.Entities.Tables;

/// <summary>
///     Lock entity to ensure only one job execution at a time.
/// </summary>
public class JobExecutionLock : BaseTableEntity
{
    /// <summary>
    ///     The name of the job.
    /// </summary>
    public required string JobName
    {
        get => PartitionKey;
        init => PartitionKey = value;
    }

    /// <summary>
    ///     The time the job is scheduled to run (in UTC).
    /// </summary>
    public required string FormattedFireTimeUtc
    {
        get => RowKey;
        init => RowKey = value;
    }

    /// <summary>
    ///     The time the job is scheduled to run (in UTC).
    /// </summary>
    public required DateTimeOffset FireTimeUtc { get; init; }

    /// <summary>
    ///     Execution ID to uniquely identify this job run.
    /// </summary>
    public required string FireInstanceId { get; init; }

    /// <summary>
    ///     Start time of the job execution (in UTC).
    /// </summary>
    public required DateTimeOffset StartTimeUtc { get; init; }

    /// <summary>
    ///     End time of the job execution (in UTC).
    /// </summary>
    public DateTimeOffset? EndTimeUtc { get; set; }

    /// <summary>
    ///     Status of the job execution.
    /// </summary>
    public required JobExecutionStatus Status { get; set; }

    /// <summary>
    ///     Error message if the job execution failed.
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    ///     Create a new <see cref="JobExecutionLock"/>.
    /// </summary>
    /// <param name="jobName"></param>
    /// <param name="fireTimeUtc"></param>
    /// <param name="dateFormat">
    ///     This format is used to create the RowKey from the fireTimeUtc. It will be used to prevent cron jobs multiple instances
    ///     running at the same time. Make sure the format is precise enough to avoid collisions.
    /// </param>
    /// <param name="fireInstanceId"></param>
    /// <returns></returns>
    public static JobExecutionLock Create(string jobName, DateTimeOffset fireTimeUtc, DateFormatTransformer dateFormat, string fireInstanceId)
        => new()
        {
            JobName = jobName,
            FormattedFireTimeUtc = dateFormat(fireTimeUtc),
            FireTimeUtc = fireTimeUtc,
            FireInstanceId = fireInstanceId,
            StartTimeUtc = DateTimeOffset.Now,
            Status = JobExecutionStatus.Running
        };

    /// <summary>
    ///     Complete the job execution lock.
    /// </summary>
    public JobExecutionLock Complete()
    {
        EndTimeUtc = DateTimeOffset.Now;
        Status = JobExecutionStatus.Completed;

        return this;
    }

    /// <summary>
    ///     Fail the job execution lock.*
    /// </summary>
    /// <param name="errorMessage"></param>
    public JobExecutionLock Fail(string errorMessage)
    {
        EndTimeUtc = DateTimeOffset.Now;
        Status = JobExecutionStatus.Failed;
        ErrorMessage = errorMessage;

        return this;
    }
}

/// <summary>
///     Enumeration of job execution statuses.
/// </summary>
public enum JobExecutionStatus
{
    /// <summary>
    ///     Running status indicates that the job is currently in progress.
    /// </summary>
    Running,

    /// <summary>
    ///     Completed status indicates that the job has finished successfully.
    /// </summary>
    Completed,

    /// <summary>
    ///     Failed status indicates that the job has encountered an error and did not complete successfully.
    /// </summary>
    Failed
}
