using System.Diagnostics;
using Microsoft.Extensions.Logging;

namespace ABS.McpServers.Services.ApiClients
{
    public sealed class ServicesApiClient : IServicesApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ServicesApiClient> _logger;

        public ServicesApiClient(HttpClient httpClient, ILogger<ServicesApiClient> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public Task<string> GetServicesAsync(CancellationToken cancellationToken = default)
        {
            return SendGetAsync(Constants.ServicesEndpoint, null, cancellationToken);
        }

        public Task<string> GetServiceInfoAsync(
            Guid serviceId,
            CancellationToken cancellationToken = default)
        {
            return SendGetAsync($"{Constants.ServicesEndpoint}/{serviceId}", serviceId, cancellationToken);
        }

        private async Task<string> SendGetAsync(
            string endpoint,
            Guid? serviceId,
            CancellationToken cancellationToken)
        {
            var stopwatch = Stopwatch.StartNew();
            _logger.LogInformation(
                "Sending request to Services API. Endpoint: {Endpoint}, ServiceId: {ServiceId}",
                endpoint,
                serviceId);

            try
            {
                using var response = await _httpClient.GetAsync(endpoint, cancellationToken);
                stopwatch.Stop();

                _logger.LogInformation(
                    "Services API responded. StatusCode: {StatusCode}, ServiceId: {ServiceId}, Duration: {Duration}ms",
                    (int)response.StatusCode,
                    serviceId,
                    stopwatch.ElapsedMilliseconds);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
                    _logger.LogError(
                        "Services API request failed. StatusCode: {StatusCode}, ServiceId: {ServiceId}, Response: {Response}",
                        (int)response.StatusCode,
                        serviceId,
                        errorContent);
                    response.EnsureSuccessStatusCode();
                }

                return await response.Content.ReadAsStringAsync(cancellationToken);
            }
            catch (OperationCanceledException ex)
            {
                _logger.LogWarning(ex,
                    "Services API request was cancelled or timed out. ServiceId: {ServiceId}",
                    serviceId);
                throw;
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex,
                    "HTTP error while calling Services API. BaseAddress: {BaseAddress}, Endpoint: {Endpoint}",
                    _httpClient.BaseAddress,
                    endpoint);
                throw;
            }
            finally
            {
                if (stopwatch.IsRunning)
                    stopwatch.Stop();

                _logger.LogDebug(
                    "Services API request completed. Endpoint: {Endpoint}, Duration: {Duration}ms",
                    endpoint,
                    stopwatch.ElapsedMilliseconds);
            }
        }
    }
}
