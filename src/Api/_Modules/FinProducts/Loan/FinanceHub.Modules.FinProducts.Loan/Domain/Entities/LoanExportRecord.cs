namespace FinanceHub.Modules.FinProducts.Loan.Domain.Entities;

public class LoanExportRecord
{
    public Guid Id { get; set; }
    public required string LoanNumber { get; set; }
    public decimal OutstandingBalance { get; set; }
    public decimal AccruedInterest { get; set; }
    public DateTime BusinessDate { get; set; }
    public string? ArtifactPath { get; set; }
    public DateTime ExportedOn { get; set; }
}
