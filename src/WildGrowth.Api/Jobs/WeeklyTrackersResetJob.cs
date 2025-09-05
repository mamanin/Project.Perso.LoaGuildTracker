using System.Globalization;
using Quartz;
using WildGrowth.Application.Commands;
using WildGrowth.Core.Mediator.Buses;
using WildGrowth.Core.Mediator.Models;
using WildGrowth.Domain.Entities.Tables.Abstractions;
using WildGrowth.Infrastructure;
using WildGrowth.Repositories.Tables;

namespace WildGrowth.Jobs;

/// <summary>
///     Job that resets the weekly tracker for the updated characters.
/// </summary>
public class WeeklyTrackersResetJob : PersistentJob
{
    private readonly ICommandBus _bus;

    /// <inheritdoc />
    protected override string JobName => nameof(WeeklyTrackersResetJob);

    /// <summary>
    ///     Trigger cron expression for the job (<c>Every Wednesday at 11:00 AM UTC</c>).
    /// </summary>
    /// <remarks>
    ///     Expression explanation:
    ///     <list type="bullet">
    ///         <item><b>0</b> - At second 0</item>
    ///         <item><b>0</b> - At minute 0</item>
    ///         <item><b>11</b> - At hour 11 AM</item>
    ///         <item><b>?</b> - Any day of month (we're specifying day of week instead)</item>
    ///         <item><b>*</b> - Every month</item>
    ///         <item><b>WED</b> - Wednesday only</item>
    ///     </list>
    /// </remarks>
    public static string CronSchedule => "0 0 11 ? * WED";

    /// <inheritdoc />
    protected override DateFormatTransformer PersistentDateFormat => 
        date => $"{date:yyyy}-W{ISOWeek.GetWeekOfYear(date.UtcDateTime)}";

    public WeeklyTrackersResetJob(
        ILogger<WeeklyTrackersResetJob> logger,
        ICommandBus bus,
        IJobExecutionLockRepository jobExecutionLockRepository)
        : base(logger, jobExecutionLockRepository)
    {
        _bus = bus ?? throw new ArgumentNullException(nameof(bus));
    }

    /// <inheritdoc />
    protected override Task ProcessAsync(IJobExecutionContext context, CancellationToken cancellationToken = default)
        => _bus.InvokeAsync<ResetTrackersCommand, Unit>(new ResetTrackersCommand(), cancellationToken);
}
