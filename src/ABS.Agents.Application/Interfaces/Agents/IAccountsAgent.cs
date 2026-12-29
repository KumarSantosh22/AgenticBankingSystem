namespace ABS.Agents.Application.Interfaces.Agents
{
    public interface IAccountsAgent
    {
       Task<string> ExecuteAsync(
       string prompt,
       CancellationToken cancellationToken = default);
    }
}
