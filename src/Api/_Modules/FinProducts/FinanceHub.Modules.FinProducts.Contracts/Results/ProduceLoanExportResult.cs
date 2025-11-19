namespace FinanceHub.Modules.FinProducts.Contracts.Results;

public record ProduceLoanExportResult(bool Success, int RecordsExported, string? ArtifactPath)
{
    public static ProduceLoanExportResult Failed() => new(false, 0, null);
}
