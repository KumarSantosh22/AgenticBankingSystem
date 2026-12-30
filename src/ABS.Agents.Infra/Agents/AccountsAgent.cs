using ABS.Agents.Application.Interfaces.Agents;
using ABS.Agents.Infra.McpConnectors;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;

namespace ABS.Agents.Infra.Agents
{
    public sealed class AccountsAgent : IAccountsAgent
    {
        private readonly IChatClient _chatClient;
        private readonly AccountsMcpConnection _accountsMcp;
        private readonly ILogger<AccountsAgent> _logger;

        public AccountsAgent(
            IChatClient chatClient,
            AccountsMcpConnection accountsMcp,
            ILogger<AccountsAgent> logger)
        {
            _chatClient = chatClient;
            _accountsMcp = accountsMcp;
            _logger = logger;
        }

        public async Task<string> ExecuteAsync(
            string prompt,
            CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Executing Accounts agent request.");

            var messages = new List<ChatMessage>
            {
                new(ChatRole.System,
                    """
                    You are the ABS Accounts specialist.
                    Use the available Accounts MCP tools whenever account information is requested.
                    Do not invent account information. If a required tool parameter is missing, ask the user for it.
                    """),
                new(ChatRole.User, prompt)
            };

            var response = await _chatClient.GetResponseAsync(
                messages,
                new ChatOptions { Tools = [.. _accountsMcp.Tools] },
                cancellationToken);

            _logger.LogInformation("Accounts agent request completed.");
            return response.Text ?? string.Empty;
        }
    }
}
