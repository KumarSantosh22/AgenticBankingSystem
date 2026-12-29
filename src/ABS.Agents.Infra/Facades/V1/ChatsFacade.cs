using ABS.Agents.Application.Interfaces.Agents;
using ABS.Agents.Application.Interfaces.API.V1;
using ABS.Core.Models.Agents;

namespace ABS.Agents.Infra.Facades.V1
{
    public class ChatsFacade : IChatsFacade
    {
        private readonly IAccountsAgent _accountsAgent;
        public ChatsFacade(IAccountsAgent accountsAgent)
        {
            _accountsAgent = accountsAgent;
        }
        public async Task<ChatResponse> AskAsync(ChatRequest request, CancellationToken cancellationToken = default)
        {
            var responseMessage = await _accountsAgent.ExecuteAsync(request.Message, cancellationToken);

            return new ChatResponse()
            {
                ChatId = request.ChatId,
                ResponseId = Guid.NewGuid(),
                UserId = request.UserId,
                Message = responseMessage,
                ResponseAt = DateTime.UtcNow
            };
        }
    }
}