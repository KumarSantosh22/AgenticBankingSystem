using ABS.Agents.Application.Interfaces.Agents;
using ABS.Agents.Application.Interfaces.API.V1;
using ABS.Core.Models.Agents;

namespace ABS.Agents.Infra.Facades.V1
{
    public class ChatsFacade : IChatsFacade
    {
        private readonly ICoordinatorAgent _coordinatorAgent;

        public ChatsFacade(ICoordinatorAgent coordinatorAgent)
        {
            _coordinatorAgent = coordinatorAgent;
        }

        public async Task<ChatResponse> AskAsync(ChatRequest request, CancellationToken cancellationToken = default)
        {
            var responseMessage = await _coordinatorAgent.ExecuteAsync(request.Message, cancellationToken);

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