using System.Linq;
using FinanceHub.Modules.Core.Data.Repository;
using FinanceHub.Modules.FinProducts.Contracts.Commands;
using FinanceHub.Modules.FinProducts.Contracts.Results;
using FinanceHub.Modules.FinProducts.Loan.Data.UnitOfWork;
using FinanceHub.Modules.FinProducts.Loan.Domain.Entities;

namespace FinanceHub.Modules.FinProducts.Loan.Services;

public class LoanExportService(ILoanGoldenUnitOfWork goldenUnitOfWork)
{
    public async Task<ProduceLoanExportResult> ExportAsync(ProduceLoanExportCommand command, CancellationToken cancellationToken)
    {
        var goldenRepo = goldenUnitOfWork.Repository<LoanGoldenRecord>();
        var exportRepo = goldenUnitOfWork.Repository<LoanExportRecord>();
        var records = await goldenRepo.GetAllAsync(cancellationToken);
        var targetedRecords = records.Where(r => DateOnly.FromDateTime(r.BusinessDate) == command.BusinessDate).ToList();

        foreach (var record in targetedRecords)
        {
            var export = new LoanExportRecord
            {
                Id = Guid.NewGuid(),
                LoanNumber = record.LoanNumber,
                OutstandingBalance = record.OutstandingBalance,
                AccruedInterest = record.AccruedInterest,
                BusinessDate = record.BusinessDate,
                ExportedOn = DateTime.UtcNow,
                ArtifactPath = command.DestinationPath ?? $"/exports/loan-{record.LoanNumber}.json"
            };

            await exportRepo.AddAsync(export, cancellationToken);
        }

        await goldenUnitOfWork.SaveChangesAsync(cancellationToken);
        return new ProduceLoanExportResult(true, targetedRecords.Count, command.DestinationPath);
    }
}
