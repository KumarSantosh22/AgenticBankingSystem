using ABS.McpServers.Transactions.ApiClients;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;
using System.ComponentModel;

namespace ABS.McpServers.Transactions.Tools;

[McpServerToolType]
public sealed class TransactionsTools
{
    private readonly ITransactionsApiClient _apiClient;
    private readonly ILogger<TransactionsTools> _logger;

    public TransactionsTools(ITransactionsApiClient apiClient, ILogger<TransactionsTools> logger)
    {
        _apiClient = apiClient;
        _logger = logger;
    }

    [McpServerTool]
    [Description("Retrieves the list of banking transactions.")]
    public async Task<string> GetTransactionsAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Executing GetTransactionsAsync.");
        try
        {
            return await _apiClient.GetTransactionsAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve transactions.");
            return $"Error retrieving transactions: {ex.Message}";
        }
    }

    [McpServerTool]
    [Description("Retrieves banking transaction information using a specific transaction ID.")]
    public async Task<string> GetTransactionInfoAsync(
        [Description("The unique GUID identifying the transaction.")] string transactionId,
        CancellationToken cancellationToken = default)
    {
        if (!Guid.TryParse(transactionId, out var parsedTransactionId))
            return "Error retrieving transaction information: transactionId must be a valid GUID.";

        _logger.LogInformation("Executing GetTransactionInfoAsync for transaction {TransactionId}.", parsedTransactionId);
        try
        {
            return await _apiClient.GetTransactionInfoAsync(parsedTransactionId, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve transaction {TransactionId}.", parsedTransactionId);
            return $"Error retrieving transaction information: {ex.Message}";
        }
    }
}
