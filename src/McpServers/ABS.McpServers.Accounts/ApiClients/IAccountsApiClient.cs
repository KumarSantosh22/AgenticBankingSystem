namespace ABS.McpServers.Accounts.ApiClients
{
    public interface IAccountsApiClient
    {
        Task<string> GetAccountsInfoAsync(
            Guid accountId,
            CancellationToken cancellationToken = default);
    }
}
