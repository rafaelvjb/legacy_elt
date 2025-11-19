using FinanceHub.Modules.FinProducts.Contracts.Commands;
using FinanceHub.Modules.FinProducts.Loan.Domain.Entities;

namespace FinanceHub.Modules.FinProducts.Loan.Adapters;

public interface ILoanDataSourceAdapter
{
    Task<IReadOnlyCollection<LoanStagingRecord>> ReadAsync(LoanDataSourceDescriptor descriptor, CancellationToken cancellationToken);
}
