using ABS.Accounts.Application.Interfaces.API.V1;
using ABS.Accounts.Application.Repositories;
using ABS.Accounts.Infra.Facades.API.V1;
using ABS.Accounts.Infra.Repositories;
using EnterpriseApp.Core.Utils.Services.Caching;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ABS.Accounts.Infra;

public static class AccountsServiceDependency
{
    public static IServiceCollection AddAccountsInfra(
        this IServiceCollection services, 
        string connectionString)
    {
        services.AddDbContext<AccountsDbContext>(options =>
        {
            options.UseNpgsql(connectionString)
            .UseSnakeCaseNamingConvention();
        });

        services.AddScoped<ICacheService, RedisCacheService>();

        services.AddScoped<IAccountsRepository, AccountsRepository>();
        services.AddScoped<IAccountsFacade, AccountsFacade>();
        return services;
    }
}
