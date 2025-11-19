using Quartz;
using System.Net.Http.Json;

namespace FinanceHub.Scheduling.Quartz.Jobs;

public class ExportJobTrigger(IHttpClientFactory httpClientFactory) : IJob
{
    public async Task Execute(IJobExecutionContext context)
    {
        var client = httpClientFactory.CreateClient("DataPipeline");
        var payload = new
        {
            businessDate = DateOnly.FromDateTime(DateTime.UtcNow.Date),
            executionId = Guid.NewGuid().ToString(),
            destinationPath = "/exports/loans.csv"
        };

        await client.PostAsJsonAsync("/loan-export/produce", payload, context.CancellationToken);
    }
}
