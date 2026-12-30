namespace ABS.McpServers.Services.ApiClients
{
    public interface IServicesApiClient
    {
        Task<string> GetServicesAsync(CancellationToken cancellationToken = default);
        Task<string> GetServiceInfoAsync(Guid serviceId, CancellationToken cancellationToken = default);
    }
}
