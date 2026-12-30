using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Client;

namespace ABS.Agents.Infra.McpConnectors
{
    public sealed class ServicesMcpConnection : IHostedService, IAsyncDisposable
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<ServicesMcpConnection> _logger;
        private HttpClient? _httpClient;
        private McpClient? _client;

        public IList<McpClientTool> Tools { get; private set; } = [];

        public ServicesMcpConnection(
            IHttpClientFactory httpClientFactory,
            ILogger<ServicesMcpConnection> logger)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Connecting to Services MCP server.");
            _httpClient = _httpClientFactory.CreateClient("ServicesMcp");

            var transport = new HttpClientTransport(
                new HttpClientTransportOptions
                {
                    Endpoint = new Uri(_httpClient.BaseAddress!, "/mcp"),
                    TransportMode = HttpTransportMode.StreamableHttp
                },
                _httpClient);

            _client = await McpClient.CreateAsync(transport, cancellationToken: cancellationToken);
            Tools = await _client.ListToolsAsync(cancellationToken: cancellationToken);

            _logger.LogInformation(
                "Connected to Services MCP. Discovered {ToolCount} tools: {ToolNames}",
                Tools.Count,
                string.Join(", ", Tools.Select(tool => tool.Name)));
        }

        public async Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Stopping Services MCP connection.");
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
