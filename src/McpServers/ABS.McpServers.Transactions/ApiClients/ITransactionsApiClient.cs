namespace ABS.McpServers.Transactions.ApiClients
{
    public interface ITransactionsApiClient
    {
        Task<string> GetTransactionsAsync(CancellationToken cancellationToken = default);
        Task<string> GetTransactionInfoAsync(Guid transactionId, CancellationToken cancellationToken = default);
    }
}
