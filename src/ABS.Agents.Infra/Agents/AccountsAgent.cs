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
            _logger.LogInformation("Executing agent request.");

            var messages = new List<ChatMessage>
        {
            new(ChatRole.System,
                """
                You are an AI banking assistant.

                Use the available Accounts MCP tools when account
                information is required.

                Do not invent account information.
                If a required tool parameter is missing, ask the user
                for the required information.
                """),

            new(ChatRole.User, prompt)
        };

            var options = new ChatOptions
            {
                Tools = [.. _accountsMcp.Tools]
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
