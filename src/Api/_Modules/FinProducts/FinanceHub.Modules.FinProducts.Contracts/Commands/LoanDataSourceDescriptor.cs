using FinanceHub.Modules.FinProducts.Contracts.Enums;

namespace FinanceHub.Modules.FinProducts.Contracts.Commands;

public record LoanDataSourceDescriptor
{
    public required string DataSourceId { get; init; }
    public required DataSourceType SourceType { get; init; }
    public string? FilePath { get; init; }
    public string? ConnectionString { get; init; }
    public string? SqlQuery { get; init; }
    public string? EndpointUrl { get; init; }
}
