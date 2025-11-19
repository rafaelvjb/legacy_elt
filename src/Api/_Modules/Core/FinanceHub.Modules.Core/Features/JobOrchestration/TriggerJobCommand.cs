using MediatR;

namespace FinanceHub.Modules.Core.Features.JobOrchestration;

public record TriggerJobCommand(string JobName, string Lane, string ExecutionId) : IRequest<Unit>;
