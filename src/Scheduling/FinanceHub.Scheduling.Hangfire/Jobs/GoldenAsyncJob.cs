using FinanceHub.Modules.FinProducts.Contracts.Commands;
using FinanceHub.Modules.FinProducts.Contracts.Results;
using MediatR;

namespace FinanceHub.Scheduling.Hangfire.Jobs;

public class GoldenAsyncJob(IMediator mediator)
{
    public Task<TransformLoanDataResult> ExecuteAsync(string executionId, DateOnly businessDate, CancellationToken cancellationToken)
    {
        var command = new TransformLoanDataCommand
        {
            ExecutionId = executionId,
            BusinessDate = businessDate
        };

        return mediator.Send(command, cancellationToken);
    }
}
