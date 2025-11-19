namespace FinanceHub.Modules.FinProducts.Contracts.Results;

public record TransformLoanDataResult(bool Success, int RecordsTransformed, TimeSpan Duration)
{
    public static TransformLoanDataResult Failed() => new(false, 0, TimeSpan.Zero);
}
