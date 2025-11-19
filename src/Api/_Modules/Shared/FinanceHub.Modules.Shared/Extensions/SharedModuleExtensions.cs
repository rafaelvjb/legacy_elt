using FinanceHub.Modules.Shared.Infrastructure.ExceptionHandling;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace FinanceHub.Modules.Shared.Extensions;

public static class SharedModuleExtensions
{
    public static IServiceCollection AddSharedModule(this IServiceCollection services)
    {
        services.AddSingleton<ExceptionHandlerMiddleware>();
        services.AddHealthChecks();
        return services;
    }

    public static IApplicationBuilder UseSharedInfrastructure(this IApplicationBuilder app)
    {
        app.UseMiddleware<ExceptionHandlerMiddleware>();
        app.UseHealthChecks("/health");
        return app;
    }
}
