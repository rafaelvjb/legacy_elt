using FinanceHub.Modules.FinProducts.Contracts.Commands;
using FinanceHub.Modules.FinProducts.Contracts.Enums;
using FinanceHub.Modules.FinProducts.Contracts.Results;
using MediatR;

namespace FinanceHub.Scheduling.Hangfire.Jobs;

public class StagingAsyncJob(IMediator mediator)
{
    public async Task<SourcingLoanDataResult> ExecuteAsync(string executionId, string? filePath, CancellationToken cancellationToken)
    {
        var command = new SourcingLoanDataCommand
        {
            ExecutionId = executionId,
            DataSource = new LoanDataSourceDescriptor
            {
                DataSourceId = "hangfire-csv",
                FilePath = filePath ?? "/shared/loan.csv",
                SourceType = DataSourceType.Csv
            }
        };

        return await mediator.Send(command, cancellationToken);
    }
}
