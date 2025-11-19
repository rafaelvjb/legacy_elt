using FinanceHub.Scheduling.Quartz.Jobs;
using FinanceHub.Scheduling.Quartz.Services;
using Microsoft.Extensions.DependencyInjection;
using Quartz;

namespace FinanceHub.Scheduling.Quartz.Extensions;

public static class QuartzSchedulerExtensions
{
    public static IServiceCollection AddFinanceHubQuartz(this IServiceCollection services)
    {
        services.AddQuartz(q =>
        {
            q.UseMicrosoftDependencyInjectionJobFactory();
            q.AddJob<StagingJobTrigger>(opts => opts.WithIdentity(nameof(StagingJobTrigger)));
            q.AddJob<GoldenJobTrigger>(opts => opts.WithIdentity(nameof(GoldenJobTrigger)));
            q.AddJob<ExportJobTrigger>(opts => opts.WithIdentity(nameof(ExportJobTrigger)));
        });
        services.AddQuartzHostedService(options => options.WaitForJobsToComplete = true);
        services.AddSingleton<QuartzJobSchedulerService>();
        return services;
    }
}
