using ABS.Agents.Application.Interfaces.Agents;
using ABS.Agents.Infra.McpConnectors;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;

namespace ABS.Agents.Infra.Agents
{
    public sealed class TransactionsAgent : ITransactionsAgent
    {
        private readonly IChatClient _chatClient;
        private readonly TransactionsMcpConnection _transactionsMcp;
        private readonly ILogger<TransactionsAgent> _logger;

        public TransactionsAgent(
            IChatClient chatClient,
            TransactionsMcpConnection transactionsMcp,
            ILogger<TransactionsAgent> logger)
        {
            _chatClient = chatClient;
            _transactionsMcp = transactionsMcp;
            _logger = logger;
        }

        public async Task<string> ExecuteAsync(
            string prompt,
            CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Executing Transactions agent request.");

            var messages = new List<ChatMessage>
            {
                new(ChatRole.System,
                    """
                    You are the ABS Transactions specialist.
                    Use the available Transactions MCP tools whenever transaction information is requested.
                    These tools are read-only. Never claim that a transaction was created, modified, or submitted.
                    Do not invent transaction information. If a transaction ID is needed but missing, ask for it.
                    """),
                new(ChatRole.User, prompt)
            };

            var response = await _chatClient.GetResponseAsync(
                messages,
                new ChatOptions { Tools = [.. _transactionsMcp.Tools] },
                cancellationToken);

            _logger.LogInformation("Transactions agent request completed.");
            return response.Text ?? string.Empty;
        }
    }
}
