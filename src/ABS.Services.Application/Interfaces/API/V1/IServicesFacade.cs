using ABS.Core.Models.Services;
using ABS.Services.Domain.Entities;
using App.Core.AppResponse;

namespace ABS.Services.Application.Interfaces.API.V1
{
    public interface IServicesFacade
    {
        Task<AppResponse<IEnumerable<Service>>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<AppResponse<Service>> GetAsync(Guid id, CancellationToken cancellationToken = default);
        Task<AppResponse<Service>> AddAsync(ServiceRequest request, CancellationToken cancellationToken = default);
        Task<AppResponse<Service>> UpdateAsync(ServiceRequest request, CancellationToken cancellationToken = default);
        Task<AppResponse<Service>> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
