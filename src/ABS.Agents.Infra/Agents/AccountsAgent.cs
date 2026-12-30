using ABS.Agents.Application.Interfaces.Agents;
using ABS.Agents.Infra.McpConnectors;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;

namespace ABS.Agents.Infra.Agents
{
    public sealed class AccountsAgent: IAccountsAgent
    {
        private readonly IChatClient _chatClient;
        private readonly AccountsMcpConnection _accountsMcp;
        private readonly TransactionsMcpConnection _transactionsMcp;
        private readonly ServicesMcpConnection _servicesMcp;
        private readonly ILogger<AccountsAgent> _logger;

        public AccountsAgent(
            IChatClient chatClient,
            AccountsMcpConnection accountsMcp,
            TransactionsMcpConnection transactionsMcp,
            ServicesMcpConnection servicesMcp,
            ILogger<AccountsAgent> logger)
        {
            _chatClient = chatClient;
            _accountsMcp = accountsMcp;
            _transactionsMcp = transactionsMcp;
            _servicesMcp = servicesMcp;
            _logger = logger;
        }

        public async Task<string> ExecuteAsync(
        string prompt,
        CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Executing agent request.");

            var messages = new List<ChatMessage>
        {
            new(ChatRole.System,
                """
                You are an AI banking assistant.

                Use the available Accounts, Transactions, and Services MCP tools when banking information is required.

                Do not invent banking information or claim that a transaction has been initiated. These tools provide read-only information.
                If a required tool parameter is missing, ask the user for the required information.
                """),

            new(ChatRole.User, prompt)
        };

            var options = new ChatOptions
            {
                Tools = [.. _accountsMcp.Tools, .. _transactionsMcp.Tools, .. _servicesMcp.Tools]
            };

            var response = await _chatClient.GetResponseAsync(
                messages,
                options,
                cancellationToken);

            _logger.LogInformation("Agent request completed.");

            return response.Text ?? string.Empty;
        }
    }
}
