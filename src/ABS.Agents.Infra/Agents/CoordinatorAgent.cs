using ABS.Agents.Application.Interfaces.Agents;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;

namespace ABS.Agents.Infra.Agents
{
    public sealed class CoordinatorAgent : ICoordinatorAgent
    {
        private readonly IChatClient _chatClient;
        private readonly IAccountsAgent _accountsAgent;
        private readonly ITransactionsAgent _transactionsAgent;
        private readonly IServicesAgent _servicesAgent;
        private readonly ILogger<CoordinatorAgent> _logger;

        public CoordinatorAgent(
            IChatClient chatClient,
            IAccountsAgent accountsAgent,
            ITransactionsAgent transactionsAgent,
            IServicesAgent servicesAgent,
            ILogger<CoordinatorAgent> logger)
        {
            _chatClient = chatClient;
            _accountsAgent = accountsAgent;
            _transactionsAgent = transactionsAgent;
            _servicesAgent = servicesAgent;
            _logger = logger;
        }

        public async Task<string> ExecuteAsync(
            string prompt,
            CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Coordinating banking agent request.");

            var tools = new List<AITool>
            {
                AIFunctionFactory.Create(
                    (string task, CancellationToken token) => _accountsAgent.ExecuteAsync(task, token),
                    "delegate_to_accounts_agent",
                    "Delegate questions about accounts, balances, account types, or account details to the Accounts specialist."),
                AIFunctionFactory.Create(
                    (string task, CancellationToken token) => _transactionsAgent.ExecuteAsync(task, token),
                    "delegate_to_transactions_agent",
                    "Delegate questions about transaction history or transaction details to the Transactions specialist."),
                AIFunctionFactory.Create(
                    (string task, CancellationToken token) => _servicesAgent.ExecuteAsync(task, token),
                    "delegate_to_services_agent",
                    "Delegate questions about available banking services, fees, or service details to the Services specialist.")
            };

            var messages = new List<ChatMessage>
            {
                new(ChatRole.System,
                    """
                    You are the ABS banking coordinator. Route each banking question to the appropriate specialist using the provided delegation tools.
                    Delegate account questions to the Accounts specialist, transaction questions to the Transactions specialist, and service/catalog questions to the Services specialist.
                    For a request involving multiple domains, call every relevant specialist and combine their results accurately.
                    Do not answer banking-data questions from memory. Base the final response on the specialists' results, and clearly state when a specialist could not provide the requested information.
                    """),
                new(ChatRole.User, prompt)
            };

            var response = await _chatClient.GetResponseAsync(
                messages,
                new ChatOptions { Tools = tools },
                cancellationToken);

            _logger.LogInformation("Banking agent coordination completed.");
            return response.Text ?? string.Empty;
        }
    }
}
