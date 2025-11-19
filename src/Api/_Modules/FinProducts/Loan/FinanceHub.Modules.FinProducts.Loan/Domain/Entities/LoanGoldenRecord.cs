namespace FinanceHub.Modules.FinProducts.Loan.Domain.Entities;

public class LoanGoldenRecord
{
    public Guid Id { get; set; }
    public required string LoanNumber { get; set; }
    public decimal OutstandingBalance { get; set; }
    public decimal AccruedInterest { get; set; }
    public DateTime BusinessDate { get; set; }
    public DateTime TransformedOn { get; set; }
}
