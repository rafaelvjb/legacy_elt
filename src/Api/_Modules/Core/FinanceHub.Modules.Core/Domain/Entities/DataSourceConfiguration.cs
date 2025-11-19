namespace FinanceHub.Modules.Core.Domain.Entities;

public class DataSourceConfiguration
{
    public Guid Id { get; set; }
    public required string Product { get; set; }
    public required string SourceIdentifier { get; set; }
    public required string ConfigurationJson { get; set; }
    public bool Enabled { get; set; } = true;
}
