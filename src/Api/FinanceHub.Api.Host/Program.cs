using FastEndpoints;
using FinanceHub.Modules.Core.Extensions;
using FinanceHub.Modules.FinProducts.Loan.Extensions;
using FinanceHub.Modules.Shared.Extensions;
using FinanceHub.Scheduling.Hangfire.Extensions;
using FinanceHub.Scheduling.Quartz.Extensions;
using Hangfire;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, loggerConfiguration) =>
    loggerConfiguration
        .ReadFrom.Configuration(context.Configuration)
        .Enrich.FromLogContext()
        .WriteTo.Console());

builder.Services.AddFastEndpoints();
builder.Services.AddCoreModule(builder.Configuration);
builder.Services.AddLoanModule(builder.Configuration);
builder.Services.AddSharedModule();
builder.Services.AddFinanceHubQuartz();
builder.Services.AddFinanceHubHangfire(builder.Configuration);

builder.Services.AddHttpClient("DataPipeline", client =>
{
    var baseAddress = builder.Configuration.GetValue<string>("Services:ApiBase") ?? "https://localhost:5001";
    client.BaseAddress = new Uri(baseAddress);
});

var app = builder.Build();

app.UseSerilogRequestLogging();
app.UseSharedInfrastructure();
app.UseAuthorization();
app.UseFastEndpoints();
app.UseHangfireDashboard("/hangfire");

app.Run();
