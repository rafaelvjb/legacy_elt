using Quartz;
using System.Net.Http.Json;

namespace FinanceHub.Scheduling.Quartz.Jobs;

public class StagingJobTrigger(IHttpClientFactory httpClientFactory) : IJob
{
    public async Task Execute(IJobExecutionContext context)
    {
        var client = httpClientFactory.CreateClient("DataPipeline");
        var payload = new
        {
            dataSource = new { dataSourceId = "quartz-csv", sourceType = "Csv", filePath = "/shared/loan.csv" },
            executionId = Guid.NewGuid().ToString()
        };

        await client.PostAsJsonAsync("/loan-staging/source-data", payload, context.CancellationToken);
    }
}
