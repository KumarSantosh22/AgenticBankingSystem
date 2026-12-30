using ABS.McpServers.Transactions.ApiClients;
using Microsoft.Extensions.DependencyInjection;

namespace ABS.McpServers.Transactions;

public static class DependencyInjection
{
    public static IServiceCollection AddTransactionsMcpDependencies(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddHttpClient<ITransactionsApiClient, TransactionsApiClient>(client =>
        {
            client.BaseAddress = new Uri(Constants.TransactionsApiBaseUrl);
        })
        .AddServiceDiscovery();

        return services;
    }
}
