namespace FinanceHub.Modules.FinProducts.Loan.Domain.Entities;

public class LoanStagingRecord
{
    public Guid Id { get; set; }
    public required string LoanNumber { get; set; }
    public decimal PrincipalAmount { get; set; }
    public decimal InterestRate { get; set; }
    public DateTime EffectiveDate { get; set; }
    public DateTime LoadDate { get; set; }
}
