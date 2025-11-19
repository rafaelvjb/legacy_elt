using System.Linq;
using FinanceHub.Modules.Core.Data.Repository;
using FinanceHub.Modules.FinProducts.Contracts.Commands;
using FinanceHub.Modules.FinProducts.Contracts.Results;
using FinanceHub.Modules.FinProducts.Loan.Data.UnitOfWork;
using FinanceHub.Modules.FinProducts.Loan.Domain.Entities;

namespace FinanceHub.Modules.FinProducts.Loan.Services;

public class LoanTransformationService(ILoanStagingUnitOfWork stagingUnitOfWork, ILoanGoldenUnitOfWork goldenUnitOfWork)
{
    public async Task<TransformLoanDataResult> TransformAsync(TransformLoanDataCommand command, CancellationToken cancellationToken)
    {
        var stagingRepo = stagingUnitOfWork.Repository<LoanStagingRecord>();
        var stagingRecords = await stagingRepo.GetAllAsync(cancellationToken);
        var goldenRepo = goldenUnitOfWork.Repository<LoanGoldenRecord>();

        foreach (var record in stagingRecords.Where(r => DateOnly.FromDateTime(r.LoadDate) == command.BusinessDate))
        {
            var golden = new LoanGoldenRecord
            {
                Id = Guid.NewGuid(),
                LoanNumber = record.LoanNumber,
                OutstandingBalance = record.PrincipalAmount * 0.98m,
                AccruedInterest = record.PrincipalAmount * record.InterestRate / 365m,
                BusinessDate = record.LoadDate.Date,
                TransformedOn = DateTime.UtcNow
            };

            await goldenRepo.AddAsync(golden, cancellationToken);
        }

        await goldenUnitOfWork.SaveChangesAsync(cancellationToken);
        return new TransformLoanDataResult(true, stagingRecords.Count, TimeSpan.FromSeconds(stagingRecords.Count));
    }
}
