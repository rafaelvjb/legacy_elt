using MediatR;
using FinanceHub.Modules.FinProducts.Contracts.Results;

namespace FinanceHub.Modules.FinProducts.Contracts.Commands;

public record ProduceLoanExportCommand : IRequest<ProduceLoanExportResult>
{
    public required DateOnly BusinessDate { get; init; }
    public required string ExecutionId { get; init; }
    public string? DestinationPath { get; init; }
}
