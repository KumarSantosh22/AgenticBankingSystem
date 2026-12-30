namespace ABS.Agents.Application.Interfaces.Agents
{
    public interface ICoordinatorAgent
    {
        Task<string> ExecuteAsync(string prompt, CancellationToken cancellationToken = default);
    }
}
