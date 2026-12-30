using ABS.Agents.Application.Interfaces.Agents;
using ABS.Agents.Application.Interfaces.API.V1;
using ABS.Agents.Infra.Agents;
using ABS.Agents.Infra.Facades.V1;
using ABS.Agents.Infra.McpConnectors;
using Google.GenAI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OpenAI.Chat;

namespace ABS.Agents.Infra
{
    public static class DependencyInjector
    {
        public static IServiceCollection AddAgentsDependencies(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // Accounts MCP configuration
            var mcpBaseUrl = configuration["AccountsMcp:BaseUrl"]
                ?? throw new InvalidOperationException(
                    "AccountsMcp:BaseUrl is not configured.");

            services.AddHttpClient("AccountsMcp", client =>
            {
                client.BaseAddress = new Uri(mcpBaseUrl);
            })
            .AddServiceDiscovery();

            var transactionsMcpBaseUrl = configuration["TransactionsMcp:BaseUrl"]
                ?? throw new InvalidOperationException("TransactionsMcp:BaseUrl is not configured.");
            services.AddHttpClient("TransactionsMcp", client =>
            {
                client.BaseAddress = new Uri(transactionsMcpBaseUrl);
            })
            .AddServiceDiscovery();

            var servicesMcpBaseUrl = configuration["ServicesMcp:BaseUrl"]
                ?? throw new InvalidOperationException("ServicesMcp:BaseUrl is not configured.");
            services.AddHttpClient("ServicesMcp", client =>
            {
                client.BaseAddress = new Uri(servicesMcpBaseUrl);
            })
            .AddServiceDiscovery();

            //// OpenAI configuration
            //var model = configuration["OpenAI:Model"]
            //    ?? "gpt-4.1-mini";

            //var apiKey = configuration["OpenAI:ApiKey"]
            //    ?? throw new InvalidOperationException(
            //        "OpenAI:ApiKey is not configured.");

            //// OpenAI Chat Client
            //services.AddSingleton<IChatClient>(serviceProvider =>
            //{
            //    var openAIChatClient = new ChatClient(model, apiKey)
            //        .AsIChatClient();

            //    return new ChatClientBuilder(openAIChatClient)
            //        .UseFunctionInvocation(
            //            serviceProvider.GetRequiredService<ILoggerFactory>())
            //        .Build();
            //});


            // Gemini configuration
            var model = configuration["Gemini:Model"]
                ?? "gemini-3.8-flash";

            var apiKey = configuration["Gemini:ApiKey"]
                ?? throw new InvalidOperationException(
                    "Gemini:ApiKey is not configured.");

            // Gemini Chat Client with automatic function invocation
            services.AddSingleton<IChatClient>(_ =>
            {
                var geminiClient = new Client(apiKey: apiKey)
                    .AsIChatClient(model);

                return geminiClient
                    .AsBuilder()
                    .UseFunctionInvocation()
                    .Build();
            });

            // MCP Connection
            services.AddSingleton<AccountsMcpConnection>();

            services.AddHostedService<AccountsMcpConnection>(
                provider => provider.GetRequiredService<AccountsMcpConnection>());

            services.AddSingleton<TransactionsMcpConnection>();
            services.AddHostedService<TransactionsMcpConnection>(
                provider => provider.GetRequiredService<TransactionsMcpConnection>());

            services.AddSingleton<ServicesMcpConnection>();
            services.AddHostedService<ServicesMcpConnection>(
                provider => provider.GetRequiredService<ServicesMcpConnection>());

            // Agents
            services.AddTransient<IAccountsAgent, AccountsAgent>();
            services.AddTransient<ITransactionsAgent, TransactionsAgent>();
            services.AddTransient<IServicesAgent, ServicesAgent>();
            services.AddTransient<ICoordinatorAgent, CoordinatorAgent>();

            // Facades
            services.AddTransient<IChatsFacade, ChatsFacade>();

            return services;
        }
    }
}