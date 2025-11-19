using Quartz;
using System.Net.Http.Json;

namespace FinanceHub.Scheduling.Quartz.Jobs;

public class GoldenJobTrigger(IHttpClientFactory httpClientFactory) : IJob
{
    public async Task Execute(IJobExecutionContext context)
    {
        var client = httpClientFactory.CreateClient("DataPipeline");
        var payload = new
        {
            businessDate = DateOnly.FromDateTime(DateTime.UtcNow.Date),
            executionId = Guid.NewGuid().ToString()
        };

        await client.PostAsJsonAsync("/loan-golden/transform-data", payload, context.CancellationToken);
    }
}
