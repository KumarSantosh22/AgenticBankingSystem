using ABS.Transactions.Application.Interfaces.API.V1;
using ABS.Transactions.Application.Repositories;
using ABS.Transactions.Infra.Facades.V1;
using ABS.Transactions.Infra.Repositories;
using EnterpriseApp.Core.Utils.Services.Caching;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ABS.Transactions.Infra
{
    public static class DependencyInjector
    {
        public static IServiceCollection AddTransactionsInfra(
            this IServiceCollection services,
            string connectionString)
        {
            services.AddDbContext<TransactionDbContext>(options =>
            {
                options.UseNpgsql(connectionString)
                    .UseSnakeCaseNamingConvention();
            });

            services.AddScoped<ICacheService, RedisCacheService>();
            services.AddScoped<ITransactionsRepository, TransactionsRepository>();
            services.AddScoped<ITransactionsFacade, TransactionFacade>();

            return services;
        }
    }
}
