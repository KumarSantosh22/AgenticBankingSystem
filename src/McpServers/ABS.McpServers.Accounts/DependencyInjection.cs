using ABS.McpServers.Accounts;
using ABS.McpServers.Accounts.ApiClients;
using ABS.McpServers.Accounts.Tools;
using Microsoft.Extensions.DependencyInjection;

namespace ABS.Accounts.MCP;

public static class DependencyInjection
{
    public static IServiceCollection AddAccountsMcpDependencies(
        this IServiceCollection services)
    {
        services.AddHttpContextAccessor();

        services.AddHttpClient<IAccountsApiClient, AccountsApiClient>(
            client =>
            {
                client.BaseAddress =
                    new Uri(Constants.AccountsApiBaseUrl);
            })
            .AddServiceDiscovery();

        return services;
    }
}