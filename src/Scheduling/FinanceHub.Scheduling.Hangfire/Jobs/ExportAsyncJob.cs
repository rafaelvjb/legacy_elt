using FinanceHub.Modules.FinProducts.Contracts.Commands;
using FinanceHub.Modules.FinProducts.Contracts.Results;
using MediatR;

namespace FinanceHub.Scheduling.Hangfire.Jobs;

public class ExportAsyncJob(IMediator mediator)
{
    public Task<ProduceLoanExportResult> ExecuteAsync(string executionId, DateOnly businessDate, string? destinationPath, CancellationToken cancellationToken)
    {
        var command = new ProduceLoanExportCommand
        {
            ExecutionId = executionId,
            BusinessDate = businessDate,
            DestinationPath = destinationPath
        };

        return mediator.Send(command, cancellationToken);
    }
}
