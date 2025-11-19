using MediatR;
using FinanceHub.Modules.FinProducts.Contracts.Results;

namespace FinanceHub.Modules.FinProducts.Contracts.Commands;

public record SourcingLoanDataCommand : IRequest<SourcingLoanDataResult>
{
    public required LoanDataSourceDescriptor DataSource { get; init; }
    public required string ExecutionId { get; init; }
}
