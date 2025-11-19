namespace FinanceHub.Modules.FinProducts.Contracts.Events;

public record LoanStagingDataSourcedEvent(string ExecutionId, int RecordsProcessed);
public record LoanDataTransformedEvent(string ExecutionId, int RecordsTransformed);
public record LoanExportProducedEvent(string ExecutionId, int RecordsExported, string? ArtifactPath);
