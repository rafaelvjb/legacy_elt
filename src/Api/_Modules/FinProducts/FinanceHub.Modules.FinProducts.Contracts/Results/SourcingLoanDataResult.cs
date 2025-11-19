namespace FinanceHub.Modules.FinProducts.Contracts.Results;

public record SourcingLoanDataResult(bool Success, int RecordsProcessed, TimeSpan Duration)
{
    public static SourcingLoanDataResult Failed() => new(false, 0, TimeSpan.Zero);
}
