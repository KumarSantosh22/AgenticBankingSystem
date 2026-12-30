namespace ABS.Agents.Application.Interfaces.Agents
{
    public interface ITransactionsAgent
    {
        Task<string> ExecuteAsync(string prompt, CancellationToken cancellationToken = default);
    }
}
