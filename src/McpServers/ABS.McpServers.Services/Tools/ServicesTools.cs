using ABS.McpServers.Services.ApiClients;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;
using System.ComponentModel;

namespace ABS.McpServers.Services.Tools;

[McpServerToolType]
public sealed class ServicesTools
{
    private readonly IServicesApiClient _apiClient;
    private readonly ILogger<ServicesTools> _logger;

    public ServicesTools(IServicesApiClient apiClient, ILogger<ServicesTools> logger)
    {
        _apiClient = apiClient;
        _logger = logger;
    }

    [McpServerTool]
    [Description("Retrieves the list of banking services.")]
    public async Task<string> GetServicesAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Executing GetServicesAsync.");
        try
        {
            return await _apiClient.GetServicesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve services.");
            return $"Error retrieving services: {ex.Message}";
        }
    }

    [McpServerTool]
    [Description("Retrieves banking service information using a specific service ID.")]
    public async Task<string> GetServiceInfoAsync(
        [Description("The unique GUID identifying the service.")] string serviceId,
        CancellationToken cancellationToken = default)
    {
        if (!Guid.TryParse(serviceId, out var parsedServiceId))
            return "Error retrieving service information: serviceId must be a valid GUID.";

        _logger.LogInformation("Executing GetServiceInfoAsync for service {ServiceId}.", parsedServiceId);
        try
        {
            return await _apiClient.GetServiceInfoAsync(parsedServiceId, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve service {ServiceId}.", parsedServiceId);
            return $"Error retrieving service information: {ex.Message}";
        }
    }
}
