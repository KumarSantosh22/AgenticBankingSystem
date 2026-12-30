using ABS.Services.Application.Interfaces.API.V1;
using ABS.Services.Application.Repositories;
using ABS.Services.Infra.Facades.API.V1;
using ABS.Services.Infra.Repositories;
using EnterpriseApp.Core.Utils.Services.Caching;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ABS.Services.Infra;

public static class ServicesServiceDependency
{
    public static IServiceCollection AddServicesInfra(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<ServicesDbContext>(options =>
        {
            options.UseNpgsql(connectionString)
                .UseSnakeCaseNamingConvention();
        });

        services.AddScoped<ICacheService, RedisCacheService>();
        services.AddScoped<IServicesRepository, ServicesRepository>();
        services.AddScoped<IServicesFacade, ServicesFacade>();

        return services;
    }
}
