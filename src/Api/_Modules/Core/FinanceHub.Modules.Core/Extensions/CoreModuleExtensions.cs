using FinanceHub.Modules.Core.Data;
using FinanceHub.Modules.Core.Data.Repository;
using FinanceHub.Modules.Core.Data.UnitOfWork;
using FinanceHub.Modules.Core.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FinanceHub.Modules.Core.Extensions;

public static class CoreModuleExtensions
{
    public static IServiceCollection AddCoreModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<CoreDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("CoreDb") ?? "Server=(localdb)\\mssqllocaldb;Database=FinanceHubCore"));

        services.AddScoped<IUnitOfWork, EfUnitOfWork<CoreDbContext>>();
        services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));

        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CoreModuleExtensions).Assembly));

        services.AddScoped<JobDateCalculationService>();
        services.AddScoped<JobOrchestratorService>();

        return services;
    }
}
