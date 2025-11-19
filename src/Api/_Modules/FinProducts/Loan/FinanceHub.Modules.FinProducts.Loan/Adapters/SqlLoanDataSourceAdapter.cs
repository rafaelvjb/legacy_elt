using FinanceHub.Modules.FinProducts.Contracts.Commands;
using FinanceHub.Modules.FinProducts.Loan.Domain.Entities;

namespace FinanceHub.Modules.FinProducts.Loan.Adapters;

public class SqlLoanDataSourceAdapter : ILoanDataSourceAdapter
{
    public Task<IReadOnlyCollection<LoanStagingRecord>> ReadAsync(LoanDataSourceDescriptor descriptor, CancellationToken cancellationToken)
    {
        IReadOnlyCollection<LoanStagingRecord> payload = new[]
        {
            new LoanStagingRecord
            {
                Id = Guid.NewGuid(),
                LoanNumber = $"{descriptor.DataSourceId}-SQL",
                PrincipalAmount = 250000,
                InterestRate = 0.0375m,
                EffectiveDate = DateTime.UtcNow.Date,
                LoadDate = DateTime.UtcNow
            }
        };

        return Task.FromResult(payload);
    }
}
