using Quartz;
using WildGrowth.Application.Commands;
using WildGrowth.Core.Mediator.Buses;
using WildGrowth.Core.Mediator.Models;
using WildGrowth.Extensions;

namespace WildGrowth.Jobs;

/// <summary>
///     Job that resets the weekly tracker for the updated characters.
/// </summary>
public class WeeklyTrackersResetJob : IJob
{
    private readonly ILogger<WeeklyTrackersResetJob> _logger;
    private readonly ICommandBus _bus;

    /// <summary>
    ///     Name of the job.
    /// </summary>
    public static string JobName => nameof(WeeklyTrackersResetJob);

    /// <summary>
    ///     Trigger cron expression for the job.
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

    public WeeklyTrackersResetJob(ILogger<WeeklyTrackersResetJob> logger, ICommandBus bus)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _bus = bus ?? throw new ArgumentNullException(nameof(bus));
    }

    /// <inheritdoc />
    public async Task Execute(IJobExecutionContext context)
    {
        _logger.InfoJobStarting(DateTime.Now, JobName);

        try
        {
            await _bus.InvokeAsync<ResetTrackersCommand, Unit>(new ResetTrackersCommand());
            _logger.InfoJobEnded(DateTime.Now, JobName);
        }
        catch (Exception e)
        {
            _logger.ErrorJobFailed(DateTime.Now, JobName, e.Message);
            throw;
        }
    }
}
