using MediatR;
using FinanceHub.Modules.Core.Features.DateCalculations.Models;
using FinanceHub.Modules.Core.Services;

namespace FinanceHub.Modules.Core.Features.DateCalculations;

public class CalculateJobExecutionDateHandler(JobDateCalculationService service) : IRequestHandler<CalculateJobExecutionDateCommand, JobExecutionDateResult>
{
    public Task<JobExecutionDateResult> Handle(CalculateJobExecutionDateCommand request, CancellationToken cancellationToken)
        => service.CalculateNextAsync(request.JobName, request.RequestedAt, cancellationToken);
}
