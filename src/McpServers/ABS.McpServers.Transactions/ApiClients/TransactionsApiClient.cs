using System.Diagnostics;
using Microsoft.Extensions.Logging;

namespace ABS.McpServers.Transactions.ApiClients
{
    public sealed class TransactionsApiClient : ITransactionsApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<TransactionsApiClient> _logger;

        public TransactionsApiClient(HttpClient httpClient, ILogger<TransactionsApiClient> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public Task<string> GetTransactionsAsync(CancellationToken cancellationToken = default)
        {
            return SendGetAsync(Constants.TransactionsEndpoint, null, cancellationToken);
        }

        public Task<string> GetTransactionInfoAsync(
            Guid transactionId,
            CancellationToken cancellationToken = default)
        {
            return SendGetAsync($"{Constants.TransactionsEndpoint}/{transactionId}", transactionId, cancellationToken);
        }

        private async Task<string> SendGetAsync(
            string endpoint,
            Guid? transactionId,
            CancellationToken cancellationToken)
        {
            var stopwatch = Stopwatch.StartNew();
            _logger.LogInformation(
                "Sending request to Transactions API. Endpoint: {Endpoint}, TransactionId: {TransactionId}",
                endpoint,
                transactionId);

            try
            {
                using var response = await _httpClient.GetAsync(endpoint, cancellationToken);
                stopwatch.Stop();

                _logger.LogInformation(
                    "Transactions API responded. StatusCode: {StatusCode}, TransactionId: {TransactionId}, Duration: {Duration}ms",
                    (int)response.StatusCode,
                    transactionId,
                    stopwatch.ElapsedMilliseconds);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
                    _logger.LogError(
                        "Transactions API request failed. StatusCode: {StatusCode}, TransactionId: {TransactionId}, Response: {Response}",
                        (int)response.StatusCode,
                        transactionId,
                        errorContent);
                    response.EnsureSuccessStatusCode();
                }

                return await response.Content.ReadAsStringAsync(cancellationToken);
            }
            catch (OperationCanceledException ex)
            {
                _logger.LogWarning(ex,
                    "Transactions API request was cancelled or timed out. TransactionId: {TransactionId}",
                    transactionId);
                throw;
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex,
                    "HTTP error while calling Transactions API. BaseAddress: {BaseAddress}, Endpoint: {Endpoint}",
                    _httpClient.BaseAddress,
                    endpoint);
                throw;
            }
            finally
            {
                if (stopwatch.IsRunning)
                    stopwatch.Stop();

                _logger.LogDebug(
                    "Transactions API request completed. Endpoint: {Endpoint}, Duration: {Duration}ms",
                    endpoint,
                    stopwatch.ElapsedMilliseconds);
            }
        }
    }
}
