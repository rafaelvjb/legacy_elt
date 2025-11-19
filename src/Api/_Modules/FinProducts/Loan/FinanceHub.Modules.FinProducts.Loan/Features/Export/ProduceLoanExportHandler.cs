using FinanceHub.Modules.FinProducts.Contracts.Commands;
using FinanceHub.Modules.FinProducts.Contracts.Results;
using FinanceHub.Modules.FinProducts.Loan.Services;
using MediatR;

namespace FinanceHub.Modules.FinProducts.Loan.Features.Export;

public class ProduceLoanExportHandler(LoanExportService service) : IRequestHandler<ProduceLoanExportCommand, ProduceLoanExportResult>
{
    public Task<ProduceLoanExportResult> Handle(ProduceLoanExportCommand request, CancellationToken cancellationToken)
        => service.ExportAsync(request, cancellationToken);
}
