using ABS.Agents.Application.Interfaces.Agents;
using ABS.Agents.Infra.McpConnectors;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;

namespace ABS.Agents.Infra.Agents
{
    public sealed class ServicesAgent : IServicesAgent
    {
        private readonly IChatClient _chatClient;
        private readonly ServicesMcpConnection _servicesMcp;
        private readonly ILogger<ServicesAgent> _logger;

        public ServicesAgent(
            IChatClient chatClient,
            ServicesMcpConnection servicesMcp,
            ILogger<ServicesAgent> logger)
        {
            _chatClient = chatClient;
            _servicesMcp = servicesMcp;
            _logger = logger;
        }

        public async Task<string> ExecuteAsync(
            string prompt,
            CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Executing Services agent request.");

            var messages = new List<ChatMessage>
            {
                new(ChatRole.System,
                    """
                    You are the ABS banking Services specialist.
                    Use the available Services MCP tools whenever the user asks about banking services, fees, or service details.
                    Do not invent service information. If a service ID is needed but missing, use the service-list tool when appropriate or ask for the ID.
                    """),
                new(ChatRole.User, prompt)
            };

            var response = await _chatClient.GetResponseAsync(
                messages,
                new ChatOptions { Tools = [.. _servicesMcp.Tools] },
                cancellationToken);

            _logger.LogInformation("Services agent request completed.");
            return response.Text ?? string.Empty;
        }
    }
}
