using FinanceHub.Scheduling.Quartz.Jobs;
using Quartz;

namespace FinanceHub.Scheduling.Quartz.Services;

public class QuartzJobSchedulerService(ISchedulerFactory schedulerFactory)
{
    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        var scheduler = await schedulerFactory.GetScheduler(cancellationToken);

        await ScheduleJobAsync<StagingJobTrigger>(scheduler, "0 */2 * * * ?", cancellationToken);
        await ScheduleJobAsync<GoldenJobTrigger>(scheduler, "0 */3 * * * ?", cancellationToken);
        await ScheduleJobAsync<ExportJobTrigger>(scheduler, "0 */4 * * * ?", cancellationToken);

        if (!scheduler.InStandbyMode)
        {
            await scheduler.Start(cancellationToken);
        }
    }

    private static async Task ScheduleJobAsync<TJob>(IScheduler scheduler, string cronExpression, CancellationToken cancellationToken)
        where TJob : IJob
    {
        var job = JobBuilder.Create<TJob>().WithIdentity(typeof(TJob).Name).Build();
        var trigger = TriggerBuilder.Create()
            .WithIdentity($"{typeof(TJob).Name}-trigger")
            .WithCronSchedule(cronExpression)
            .Build();

        await scheduler.ScheduleJob(job, trigger, cancellationToken);
    }
}
