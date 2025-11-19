using FastEndpoints;
using FinanceHub.Modules.FinProducts.Contracts.Commands;
using FinanceHub.Modules.FinProducts.Contracts.Enums;
using FinanceHub.Modules.FinProducts.Contracts.Results;

namespace FinanceHub.Modules.FinProducts.Loan.Endpoints.Staging;

public class SourceLoanDataEndpoint : Endpoint<SourcingLoanDataCommand, SourcingLoanDataResult>
{
    public override void Configure()
    {
        Post("/loan-staging/source-data");
        Policies("DataEngineer");
    }

    public override async Task HandleAsync(SourcingLoanDataCommand req, CancellationToken ct)
    {
        if (req.DataSource.FilePath is null)
        {
            req = req with
            {
                DataSource = req.DataSource with
                {
                    FilePath = "/shared/default-loans.csv",
                    SourceType = DataSourceType.Csv
                }
            };
        }

        var result = await Mediator.Send(req, ct);
        await SendAsync(result, cancellation: ct);
    }
}
