namespace FinanceHub.Modules.Core.Domain.Entities;

public class JobExecutionLog
{
    public Guid Id { get; set; }
    public required string JobName { get; set; }
    public required string ExecutionId { get; set; }
    public DateTimeOffset StartedOn { get; set; }
    public DateTimeOffset? CompletedOn { get; set; }
    public required string Status { get; set; }
    public int RecordsProcessed { get; set; }
}
