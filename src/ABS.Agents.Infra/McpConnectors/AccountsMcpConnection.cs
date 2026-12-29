using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Client;

namespace ABS.Agents.Infra.McpConnectors
{
    public sealed class AccountsMcpConnection : IHostedService, IAsyncDisposable
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<AccountsMcpConnection> _logger;

        private HttpClient? _httpClient;
        private McpClient? _client;

        public IList<McpClientTool> Tools { get; private set; } = [];

        public AccountsMcpConnection(
            IHttpClientFactory httpClientFactory,
            ILogger<AccountsMcpConnection> logger)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Connecting to Accounts MCP server.");

            _httpClient = _httpClientFactory.CreateClient("AccountsMcp");

            var transport = new HttpClientTransport(
                new HttpClientTransportOptions
                {
                    Endpoint = new Uri(_httpClient.BaseAddress!, "/mcp"),
                    TransportMode = HttpTransportMode.StreamableHttp
                },
                _httpClient);

            _client = await McpClient.CreateAsync(
                transport,
                cancellationToken: cancellationToken);

            Tools = await _client.ListToolsAsync(
                cancellationToken: cancellationToken);

            _logger.LogInformation(
                "Connected to Accounts MCP. Discovered {ToolCount} tools: {ToolNames}",
                Tools.Count,
                string.Join(", ", Tools.Select(x => x.Name)));
        }

        public async Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Stopping Accounts MCP connection.");

            await DisposeAsync();
        }

        public async ValueTask DisposeAsync()
        {
            if (_client is not null)
            {
                await _client.DisposeAsync();
                _client = null;
            }

            _httpClient?.Dispose();
            _httpClient = null;
        }
    }
}