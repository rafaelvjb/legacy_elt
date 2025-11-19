using FastEndpoints;
using FinanceHub.Modules.FinProducts.Contracts.Commands;
using FinanceHub.Modules.FinProducts.Contracts.Results;

namespace FinanceHub.Modules.FinProducts.Loan.Endpoints.Export;

public class ProduceLoanExportEndpoint : Endpoint<ProduceLoanExportCommand, ProduceLoanExportResult>
{
    public override void Configure()
    {
        Post("/loan-export/produce");
        Policies("DataEngineer");
    }

    public override async Task HandleAsync(ProduceLoanExportCommand req, CancellationToken ct)
    {
        var result = await Mediator.Send(req, ct);
        await SendAsync(result, cancellation: ct);
    }
}
