using FinanceHub.Modules.Core.Features.JobOrchestration;
using FinanceHub.Modules.FinProducts.Contracts.Commands;
using MediatR;

namespace FinanceHub.Modules.Core.Services;

public class JobOrchestratorService(IMediator mediator)
{
    public async Task<Unit> TriggerAsync(TriggerJobCommand command, CancellationToken cancellationToken)
    {
        switch (command.Lane)
        {
            case "staging":
                await mediator.Send(new SourcingLoanDataCommand
                {
                    ExecutionId = command.ExecutionId,
                    DataSource = new LoanDataSourceDescriptor
                    {
                        DataSourceId = "default-csv",
                        SourceType = Contracts.Enums.DataSourceType.Csv,
                        FilePath = "/shared/loan.csv"
                    }
                }, cancellationToken);
                break;
            case "golden":
                await mediator.Send(new TransformLoanDataCommand
                {
                    ExecutionId = command.ExecutionId,
                    BusinessDate = DateOnly.FromDateTime(DateTime.UtcNow.Date)
                }, cancellationToken);
                break;
            case "export":
                await mediator.Send(new ProduceLoanExportCommand
                {
                    ExecutionId = command.ExecutionId,
                    BusinessDate = DateOnly.FromDateTime(DateTime.UtcNow.Date)
                }, cancellationToken);
                break;
            default:
                throw new InvalidOperationException($"Unsupported lane '{command.Lane}'");
        }

        return Unit.Value;
    }
}
