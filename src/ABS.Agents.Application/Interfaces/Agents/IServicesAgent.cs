namespace ABS.Agents.Application.Interfaces.Agents
{
    public interface IServicesAgent
    {
        Task<string> ExecuteAsync(string prompt, CancellationToken cancellationToken = default);
    }
}
