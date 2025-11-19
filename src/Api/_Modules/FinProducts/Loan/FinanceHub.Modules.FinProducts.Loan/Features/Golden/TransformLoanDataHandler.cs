using FinanceHub.Modules.FinProducts.Contracts.Commands;
using FinanceHub.Modules.FinProducts.Contracts.Results;
using FinanceHub.Modules.FinProducts.Loan.Services;
using MediatR;

namespace FinanceHub.Modules.FinProducts.Loan.Features.Golden;

public class TransformLoanDataHandler(LoanTransformationService service) : IRequestHandler<TransformLoanDataCommand, TransformLoanDataResult>
{
    public Task<TransformLoanDataResult> Handle(TransformLoanDataCommand request, CancellationToken cancellationToken)
        => service.TransformAsync(request, cancellationToken);
}
