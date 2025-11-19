using FinanceHub.Modules.FinProducts.Contracts.Commands;
using FinanceHub.Modules.FinProducts.Contracts.Results;
using FinanceHub.Modules.FinProducts.Loan.Services;
using MediatR;

namespace FinanceHub.Modules.FinProducts.Loan.Features.Staging;

public class SourcingLoanDataHandler(LoanStagingService service) : IRequestHandler<SourcingLoanDataCommand, SourcingLoanDataResult>
{
    public Task<SourcingLoanDataResult> Handle(SourcingLoanDataCommand request, CancellationToken cancellationToken)
        => service.SourceAsync(request, cancellationToken);
}
