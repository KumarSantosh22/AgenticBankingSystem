using ABS.Core.Models.Agents;

namespace ABS.Agents.Application.Interfaces.API.V1
{
    public interface IChatsFacade
    {
        Task<ChatResponse> AskAsync(ChatRequest request, CancellationToken cancellationToken = default);
    }
}
