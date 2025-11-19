using FastEndpoints;
using FinanceHub.Modules.FinProducts.Contracts.Commands;
using FinanceHub.Modules.FinProducts.Contracts.Results;

namespace FinanceHub.Modules.FinProducts.Loan.Endpoints.Golden;

public class TransformLoanDataEndpoint : Endpoint<TransformLoanDataCommand, TransformLoanDataResult>
{
    public override void Configure()
    {
        Post("/loan-golden/transform-data");
        Policies("DataEngineer");
    }

    public override async Task HandleAsync(TransformLoanDataCommand req, CancellationToken ct)
    {
        var result = await Mediator.Send(req, ct);
        await SendAsync(result, cancellation: ct);
    }
}
