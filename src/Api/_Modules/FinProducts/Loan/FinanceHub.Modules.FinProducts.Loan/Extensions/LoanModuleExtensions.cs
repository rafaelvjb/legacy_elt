using FinanceHub.Modules.FinProducts.Loan.Adapters;
using FinanceHub.Modules.FinProducts.Loan.Data.Contexts;
using FinanceHub.Modules.FinProducts.Loan.Data.UnitOfWork;
using FinanceHub.Modules.FinProducts.Loan.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FinanceHub.Modules.FinProducts.Loan.Extensions;

public static class LoanModuleExtensions
{
    public static IServiceCollection AddLoanModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<LoanStagingDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("LoanStagingDb") ?? "Server=(localdb)\\mssqllocaldb;Database=FinanceHubStaging"));
        services.AddDbContext<LoanGoldenDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("LoanGoldenDb") ?? "Server=(localdb)\\mssqllocaldb;Database=FinanceHubGolden"));

        services.AddScoped<ILoanStagingUnitOfWork, LoanStagingUnitOfWork>();
        services.AddScoped<ILoanGoldenUnitOfWork, LoanGoldenUnitOfWork>();

        services.AddScoped<CsvLoanDataSourceAdapter>();
        services.AddScoped<SqlLoanDataSourceAdapter>();
        services.AddScoped<LoanDataSourceAdapterFactory>();

        services.AddScoped<LoanStagingService>();
        services.AddScoped<LoanTransformationService>();
        services.AddScoped<LoanExportService>();

        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(LoanModuleExtensions).Assembly));

        return services;
    }
}
