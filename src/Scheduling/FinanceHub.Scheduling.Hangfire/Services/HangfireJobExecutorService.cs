using FinanceHub.Scheduling.Hangfire.Jobs;
using Hangfire;

namespace FinanceHub.Scheduling.Hangfire.Services;

public class HangfireJobExecutorService
{
    public void EnqueueStagingJob(string executionId, string? filePath)
        => BackgroundJob.Enqueue<StagingAsyncJob>(job => job.ExecuteAsync(executionId, filePath, CancellationToken.None));

    public void EnqueueGoldenJob(string executionId, DateOnly businessDate)
        => BackgroundJob.Enqueue<GoldenAsyncJob>(job => job.ExecuteAsync(executionId, businessDate, CancellationToken.None));

    public void EnqueueExportJob(string executionId, DateOnly businessDate, string? destinationPath)
        => BackgroundJob.Enqueue<ExportAsyncJob>(job => job.ExecuteAsync(executionId, businessDate, destinationPath, CancellationToken.None));
}
