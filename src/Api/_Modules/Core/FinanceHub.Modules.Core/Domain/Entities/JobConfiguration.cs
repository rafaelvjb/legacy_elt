namespace FinanceHub.Modules.Core.Domain.Entities;

public class JobConfiguration
{
    public Guid Id { get; set; }
    public required string JobName { get; set; }
    public required string CronExpression { get; set; }
    public bool Enabled { get; set; } = true;
    public required string Lane { get; set; }
}
