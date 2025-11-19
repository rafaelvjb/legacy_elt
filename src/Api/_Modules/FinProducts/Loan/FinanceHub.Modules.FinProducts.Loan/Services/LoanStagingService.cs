using FinanceHub.Modules.Core.Data.Repository;
using FinanceHub.Modules.FinProducts.Contracts.Commands;
using FinanceHub.Modules.FinProducts.Contracts.Results;
using FinanceHub.Modules.FinProducts.Loan.Adapters;
using FinanceHub.Modules.FinProducts.Loan.Data.UnitOfWork;
using FinanceHub.Modules.FinProducts.Loan.Domain.Entities;

namespace FinanceHub.Modules.FinProducts.Loan.Services;

public class LoanStagingService(LoanDataSourceAdapterFactory factory, ILoanStagingUnitOfWork unitOfWork)
{
    public async Task<SourcingLoanDataResult> SourceAsync(SourcingLoanDataCommand command, CancellationToken cancellationToken)
    {
        var adapter = factory.Resolve(command.DataSource.SourceType);
        var records = await adapter.ReadAsync(command.DataSource, cancellationToken);
        var repository = unitOfWork.Repository<LoanStagingRecord>();

        foreach (var record in records)
        {
            await repository.AddAsync(record, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return new SourcingLoanDataResult(true, records.Count, TimeSpan.FromSeconds(records.Count));
    }
}
