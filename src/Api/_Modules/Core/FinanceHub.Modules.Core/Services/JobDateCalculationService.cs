using FinanceHub.Modules.Core.Data.Repository;
using FinanceHub.Modules.Core.Domain.Entities;
using FinanceHub.Modules.Core.Features.DateCalculations.Models;

namespace FinanceHub.Modules.Core.Services;

public class JobDateCalculationService(IRepository<JobConfiguration> repository)
{
    public async Task<JobExecutionDateResult> CalculateNextAsync(string jobName, DateTimeOffset requestedAt, CancellationToken cancellationToken)
    {
        var jobConfig = (await repository.FindAsync(j => j.JobName == jobName, cancellationToken)).FirstOrDefault();
        if (jobConfig is null)
        {
            return new JobExecutionDateResult(requestedAt, $"Job '{jobName}' not configured");
        }

        var baseDate = requestedAt.AddMinutes(5);
        if (!jobConfig.Enabled)
        {
            baseDate = baseDate.AddDays(1);
        }

        return new JobExecutionDateResult(baseDate, jobConfig.Enabled ? "Calculated via default window" : "Job disabled - scheduled for review");
    }
}
