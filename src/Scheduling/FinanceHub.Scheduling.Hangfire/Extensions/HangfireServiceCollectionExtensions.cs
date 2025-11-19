using FinanceHub.Scheduling.Hangfire.Jobs;
using FinanceHub.Scheduling.Hangfire.Services;
using Hangfire;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FinanceHub.Scheduling.Hangfire.Extensions;

public static class HangfireServiceCollectionExtensions
{
    public static IServiceCollection AddFinanceHubHangfire(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHangfire(config => config
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UseSqlServerStorage(configuration.GetConnectionString("HangfireDb") ?? "Server=(localdb)\\mssqllocaldb;Database=FinanceHubHangfire"));

        services.AddHangfireServer();
        services.AddScoped<HangfireJobExecutorService>();
        services.AddScoped<StagingAsyncJob>();
        services.AddScoped<GoldenAsyncJob>();
        services.AddScoped<ExportAsyncJob>();
        return services;
    }
}
