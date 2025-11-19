using FinanceHub.Modules.FinProducts.Contracts.Commands;
using FinanceHub.Modules.FinProducts.Loan.Domain.Entities;

namespace FinanceHub.Modules.FinProducts.Loan.Adapters;

public class CsvLoanDataSourceAdapter : ILoanDataSourceAdapter
{
    public Task<IReadOnlyCollection<LoanStagingRecord>> ReadAsync(LoanDataSourceDescriptor descriptor, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        IReadOnlyCollection<LoanStagingRecord> payload = new[]
        {
            new LoanStagingRecord
            {
                Id = Guid.NewGuid(),
                LoanNumber = $"{descriptor.DataSourceId}-001",
                PrincipalAmount = 100000,
                InterestRate = 0.05m,
                EffectiveDate = now.Date,
                LoadDate = now
            }
        };

        return Task.FromResult(payload);
    }
}
