using MediatR;
using FinanceHub.Modules.Core.Services;

namespace FinanceHub.Modules.Core.Features.JobOrchestration;

public class TriggerJobHandler(JobOrchestratorService orchestrator) : IRequestHandler<TriggerJobCommand>
{
    public Task<Unit> Handle(TriggerJobCommand request, CancellationToken cancellationToken)
        => orchestrator.TriggerAsync(request, cancellationToken);
}
