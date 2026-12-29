using System.Diagnostics;
using Microsoft.Extensions.Logging;

namespace ABS.McpServers.Accounts.ApiClients
{
    public sealed class AccountsApiClient : IAccountsApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<AccountsApiClient> _logger;

        public AccountsApiClient(
            HttpClient httpClient,
            ILogger<AccountsApiClient> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<string> GetAccountsInfoAsync(
            Guid accountId,
            CancellationToken cancellationToken = default)
        {
            var endpoint =
                $"{Constants.GetAccountEndpoint}/{accountId}";

            var stopwatch = Stopwatch.StartNew();

            _logger.LogInformation(
                "Sending request to Accounts API. Endpoint: {Endpoint}, AccountId: {AccountId}",
                endpoint,
                accountId);

            try
            {
                using var response = await _httpClient.GetAsync(
                    endpoint,
                    cancellationToken);

                stopwatch.Stop();

                _logger.LogInformation(
                    "Accounts API responded. StatusCode: {StatusCode}, AccountId: {AccountId}, Duration: {Duration}ms",
                    (int)response.StatusCode,
                    accountId,
                    stopwatch.ElapsedMilliseconds);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync(
                        cancellationToken);

                    _logger.LogError(
                        "Accounts API request failed. StatusCode: {StatusCode}, AccountId: {AccountId}, Response: {Response}",
                        (int)response.StatusCode,
                        accountId,
                        errorContent);

                    response.EnsureSuccessStatusCode();
                }

                var result = await response.Content.ReadAsStringAsync(
                    cancellationToken);

                _logger.LogInformation(
                    "Successfully retrieved account information. AccountId: {AccountId}",
                    accountId);

                return result;
            }
            catch (OperationCanceledException ex)
            {
                _logger.LogWarning(
                    ex,
                    "Accounts API request was cancelled or timed out. AccountId: {AccountId}",
                    accountId);

                throw;
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(
                    ex,
                    "HTTP error while calling Accounts API. BaseAddress: {BaseAddress}, Endpoint: {Endpoint}, AccountId: {AccountId}",
                    _httpClient.BaseAddress,
                    endpoint,
                    accountId);

                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Unexpected error while retrieving account information. AccountId: {AccountId}",
                    accountId);

                throw;
            }
            finally
            {
                if (stopwatch.IsRunning)
                {
                    stopwatch.Stop();
                }

                _logger.LogDebug(
                    "Accounts API request completed. AccountId: {AccountId}, Duration: {Duration}ms",
                    accountId,
                    stopwatch.ElapsedMilliseconds);
            }
        }
    }
}