using ABS.McpServers.Services.ApiClients;
using Microsoft.Extensions.DependencyInjection;

namespace ABS.McpServers.Services;

public static class DependencyInjection
{
    public static IServiceCollection AddServicesMcpDependencies(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddHttpClient<IServicesApiClient, ServicesApiClient>(client =>
        {
            client.BaseAddress = new Uri(Constants.ServicesApiBaseUrl);
        })
        .AddServiceDiscovery();

        return services;
    }
}
